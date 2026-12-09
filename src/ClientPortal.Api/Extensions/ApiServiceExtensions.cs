using System.Text;
using System.Threading.RateLimiting;
using Azure.Monitor.OpenTelemetry.AspNetCore;
using ClientPortal.Api.Common;
using ClientPortal.Application.Common.Security;
using ClientPortal.Infrastructure.LegacyXmlApi;
using ClientPortal.Infrastructure.Options;
using ClientPortal_API.Utility.v1;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using OpenTelemetry.Logs;

namespace ClientPortal.Api.Extensions;

/// <summary>Host-level services: HTTP pipeline concerns, security, telemetry and API documentation.</summary>
public static class ApiServiceExtensions
{
    public static WebApplicationBuilder AddApi(this WebApplicationBuilder builder)
    {
        var services = builder.Services;

        // nginx on the same host terminates TLS and forwards the client address.
        services.Configure<ForwardedHeadersOptions>(options =>
            options.ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto);

        services.AddHttpContextAccessor();
        services.AddScoped<ICurrentUser, HttpContextCurrentUser>();

        // One place that turns exceptions into error responses (see UseApi).
        services.AddExceptionHandler<ApiExceptionHandler>();

        // Keep internal exception text out of the 5xx bodies that legacy actions still build by hand (plan S4).
        services.AddControllers(options => options.Filters.Add<ServerErrorSanitizingFilter>());

        services.AddAuthRateLimiting();
        builder.AddTelemetry();
        services.AddJwtAuthentication();
        services.AddSwagger();

        // /health: the process is up. /health/ready: dependencies are reachable (SQL is added by AddLegacyFeatures).
        services.AddHealthChecks().AddCheck<XmlApiHealthCheck>("xml-api", tags: new[] { HealthTags.Ready });

        return builder;
    }

    /// <summary>Limits login and refresh attempts per client IP (plan S8).</summary>
    private static void AddAuthRateLimiting(this IServiceCollection services)
    {
        services.AddRateLimiter(options =>
        {
            options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
            options.AddPolicy(RateLimitPolicies.Auth, httpContext =>
            {
                var config = httpContext.RequestServices.GetRequiredService<IConfiguration>();
                return RateLimitPartition.GetFixedWindowLimiter(
                    httpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown",
                    _ => new FixedWindowRateLimiterOptions
                    {
                        PermitLimit = config.GetValue("RateLimiting:Auth:PermitLimit", 20),
                        Window = TimeSpan.FromSeconds(config.GetValue("RateLimiting:Auth:WindowSeconds", 60)),
                        QueueLimit = 0,
                    });
            });
        });
    }

    /// <summary>
    /// Azure Monitor OpenTelemetry distro, when <c>APPLICATIONINSIGHTS_CONNECTION_STRING</c> is set. Requests,
    /// dependencies (SQL, HTTP) and logs go to the same Application Insights resource as before.
    /// </summary>
    private static void AddTelemetry(this WebApplicationBuilder builder)
    {
        var connectionString = builder.Configuration["APPLICATIONINSIGHTS_CONNECTION_STRING"];
        if (string.IsNullOrWhiteSpace(connectionString))
        {
            return;
        }

        builder.Services.AddOpenTelemetry().UseAzureMonitor(options => options.ConnectionString = connectionString);

        // The old Application Insights logger sent Warning and above only. Keep that (and the ingestion cost)
        // unless Logging:OpenTelemetry:LogLevel:Default is set.
        if (builder.Configuration["Logging:OpenTelemetry:LogLevel:Default"] is null)
        {
            builder.Logging.AddFilter<OpenTelemetryLoggerProvider>(null, LogLevel.Warning);
        }
    }

    /// <summary>
    /// JWT bearer authentication from <see cref="JwtOptions"/>, which is validated when the app starts
    /// (a key under 32 bytes stops the deploy with a clear message instead of failing every request).
    /// </summary>
    private static void AddJwtAuthentication(this IServiceCollection services)
    {
        services.AddAuthentication().AddJwtBearer();

        services.AddOptions<JwtBearerOptions>(JwtBearerDefaults.AuthenticationScheme)
            .Configure<IOptions<JwtOptions>>((bearer, jwt) =>
            {
                bearer.SaveToken = true;
                bearer.TokenValidationParameters = new TokenValidationParameters
                {
                    // Issuer and audience are not validated yet (plan S6, Phase 5).
                    ValidateIssuer = false,
                    ValidateAudience = false,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    ValidIssuer = jwt.Value.Issuer,
                    ValidAudience = jwt.Value.Audience,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt.Value.Key)),
                };
            });
    }

    private static void AddSwagger(this IServiceCollection services)
    {
        services.AddEndpointsApiExplorer();
        services.AddSwaggerGen(options =>
        {
            options.SwaggerDoc("v1", new OpenApiInfo { Title = "ClientPortal API", Version = "v1" });
            options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
            {
                In = ParameterLocation.Header,
                Description = "Please enter a valid token",
                Name = "Authorization",
                Type = SecuritySchemeType.Http,
                BearerFormat = "JWT",
                Scheme = "Bearer",
            });
            options.AddSecurityRequirement(new OpenApiSecurityRequirement
            {
                {
                    new OpenApiSecurityScheme
                    {
                        Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" },
                    },
                    Array.Empty<string>()
                },
            });
            options.CustomSchemaIds(type => type.FullName?.Replace("+", "."));

            var xmlFile = $"{typeof(Program).Assembly.GetName().Name}.xml";
            options.IncludeXmlComments(Path.Combine(AppContext.BaseDirectory, xmlFile));
        });
    }
}

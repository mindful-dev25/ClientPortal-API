using ClientPortal_API.Data.v1;
using ClientPortal_API.Services.v1;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System.Text;
using System.Reflection;
using ClientPortal_API.DTOs.v1;
using ClientPortal_API.Services.v1.Orders;
using ClientPortal_API.Services.v1.Asn;
using ClientPortal_API.Services.v1.Inventory;
using ClientPortal_API.Services.v1.ShipMethodList;
using ClientPortal_API.Services.v1.Facility;
using ClientPortal_API.Services.v1.Inventory.XMLService;
using ClientPortal_API.Services.v1.Orders.XMLService;
using ClientPortal_API.Schemas.v1;
using ClientPortal_API.Utility.v1;
using Microsoft.AspNetCore.RateLimiting;
using System.Threading.RateLimiting;
using Azure.Monitor.OpenTelemetry.AspNetCore;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using OpenTelemetry.Logs;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.Configure<ForwardedHeadersOptions>(options =>
{
    options.ForwardedHeaders =
        ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto;
});

// Add db connection
builder.Services.AddDbContext<DataContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("OWDDB")));

builder.Services.Configure<Microsoft.AspNetCore.Mvc.ApiBehaviorOptions>(options
    => options.SuppressModelStateInvalidFilter = true);
// Add Services
builder.Services.AddScoped<IWidgetService, WidgetService>();
builder.Services.AddScoped<IGridService<GridResult<GridDTO.GetOrder>, GridDTO.GetOrderGridSearchParameters>, OrderGridService>();
builder.Services.AddScoped<IGridService<GridResult<GridDTO.GetInventory>, GridDTO.GetInventoryGridSearchParameters>, InventoryGridService>();
builder.Services.AddScoped<IGridService<GridResult<GridDTO.GetAsn>, GridDTO.GetAsnGridSearchParameters>, AsnGridService>();
builder.Services.AddScoped<IDashboardService, DashboardService>();
builder.Services.AddScoped<JWTService>();
builder.Services.AddScoped<UserService>();
builder.Services.AddScoped<IOrderService, OrderService>();
builder.Services.AddXmlApiClient<IXmlOrderService, XmlOrderService>(TimeSpan.FromSeconds(60));

builder.Services.AddScoped<IAsnService, AsnService>();
builder.Services.AddScoped<IInventoryService, InventoryService>();
builder.Services.AddXmlApiClient<IXmlInventoryService, XmlInventoryService>(TimeSpan.FromSeconds(30));
builder.Services.AddScoped<IShipMethodListService, ShipMethodListService>();
builder.Services.AddScoped<IFacilityService, FacilityService>();

builder.Services.AddSingleton<ICacheInvalidator, CacheInvalidator>();

// Keep internal exception text out of 5xx responses (plan S4).
builder.Services.AddControllers(options => options.Filters.Add<ServerErrorSanitizingFilter>());

// Limit login and refresh attempts per client IP (plan S8). Behind nginx on the same host the
// forwarded-headers middleware below supplies the real client IP.
builder.Services.AddRateLimiter(options =>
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

// Telemetry: Azure Monitor OpenTelemetry distro (replaces the classic Application Insights SDK).
// Requests, dependencies (SQL, HTTP) and logs go to the same Application Insights resource as before.
var appInsightsConnectionString = builder.Configuration["APPLICATIONINSIGHTS_CONNECTION_STRING"];
if (!string.IsNullOrWhiteSpace(appInsightsConnectionString))
{
    builder.Services.AddOpenTelemetry().UseAzureMonitor(options => options.ConnectionString = appInsightsConnectionString);

    // The old Application Insights logger sent Warning and above only. Keep that (and the ingestion cost)
    // unless Logging:OpenTelemetry:LogLevel:Default is set.
    if (builder.Configuration["Logging:OpenTelemetry:LogLevel:Default"] is null)
    {
        builder.Logging.AddFilter<OpenTelemetryLoggerProvider>(null, LogLevel.Warning);
    }
}

// Health: /health (process is up) and /health/ready (SQL Server and the XML API are reachable).
builder.Services.AddXmlApiClient<XmlApiHealthCheck, XmlApiHealthCheck>(TimeSpan.FromSeconds(10));
builder.Services.AddHealthChecks()
    .AddDbContextCheck<DataContext>("sql", tags: new[] { HealthTags.Ready })
    .AddCheck<XmlApiHealthCheck>("xml-api", tags: new[] { HealthTags.Ready });

builder.Services.AddLogging();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(option =>
{
    option.SwaggerDoc("v1", new OpenApiInfo { Title = "ClientPortal API", Version = "v1" });
    option.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        In = ParameterLocation.Header,
        Description = "Please enter a valid token",
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        BearerFormat = "JWT",
        Scheme = "Bearer"
    });
    option.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type=ReferenceType.SecurityScheme,
                    Id="Bearer"
                }
            },
            new string[]{}
        }
    });
    option.CustomSchemaIds(s => s.FullName?.Replace("+", "."));

    var xmlFilename = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
    option.IncludeXmlComments(Path.Combine(AppContext.BaseDirectory, xmlFilename));
});


builder.Services.AddAuthentication()
                .AddJwtBearer(o =>
                {
                    try
                    {
                        var Key = Encoding.UTF8.GetBytes(builder.Configuration["JWT:Key"] ?? string.Empty);

                        o.SaveToken = true;
                        o.TokenValidationParameters = new TokenValidationParameters
                        {
                            ValidateIssuer = false,
                            ValidateAudience = false,
                            ValidateLifetime = true,
                            ValidateIssuerSigningKey = true,
                            ValidIssuer = builder.Configuration["JWT:Issuer"],
                            ValidAudience = builder.Configuration["JWT:Audience"],
                            IssuerSigningKey = new SymmetricSecurityKey(Key)
                        };
                    }
                    catch (Exception)
                    {
                        throw;
                    }
                });


// Microsoft.IdentityModel 7+ rejects HMAC-SHA256 keys shorter than 256 bits (IDX10720) on every sign and
// validate. Check when the app starts, so a short key stops the deploy with a clear message.
builder.Services.AddOptions<JwtBearerOptions>(JwtBearerDefaults.AuthenticationScheme)
    .Validate(
        o => o.TokenValidationParameters.IssuerSigningKey is SymmetricSecurityKey { KeySize: >= 256 },
        "JWT:Key must be at least 32 bytes (256 bits) long.")
    .ValidateOnStart();

// In-Memory Caching
builder.Services.AddMemoryCache();

var app = builder.Build();

app.UseForwardedHeaders();

// Prefix the reverse proxy puts in front of the API's own routes (nginx serves /api/... and strips it, so
// public URLs look like /api/api/v1/...). Only Swagger needs it, to build public URLs. Replaces the
// hard-coded "/api" that applied whenever the environment was not Development. UsePathBase is not used:
// every route already starts with /api, so it would strip that from every request.
var publicPathBase = app.Configuration["PublicPathBase"]?.TrimEnd('/') ?? string.Empty;

// Developer exception page only in Development; elsewhere a generic error body (plan S4).
if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
}
else
{
    app.UseExceptionHandler(errorApp => errorApp.Run(async context =>
    {
        context.Response.StatusCode = StatusCodes.Status500InternalServerError;
        await context.Response.WriteAsJsonAsync(new API.ErrorResponses
        {
            errorResponses = new[]
            {
                new API.ErrorResponse
                {
                    errorCode = "UNHANDLED_ERROR",
                    errorMessage = ServerErrorSanitizingFilter.GenericMessage,
                    errorDetails = $"Trace id: {System.Diagnostics.Activity.Current?.Id ?? context.TraceIdentifier}",
                },
            },
        });
    }));
}

app.UseRateLimiter();

app.UseAuthentication();

// Swagger. With a public path base, the document's server URL and the UI's document URL include it,
// so "Try it out" works through the proxy.
app.UseSwagger(c =>
{
    if (publicPathBase.Length > 0)
    {
        c.PreSerializeFilters.Add((swaggerDoc, httpReq) =>
        {
            swaggerDoc.Servers = new List<OpenApiServer> { new OpenApiServer { Url = $"{httpReq.Scheme}://{httpReq.Host.Value}{publicPathBase}" } };
        });
    }
});

app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint($"{publicPathBase}/swagger/v1/swagger.json", "ClientPortal API");
});

app.UseAuthorization();

app.MapHealthChecks("/health", new HealthCheckOptions { Predicate = _ => false }).AllowAnonymous();
app.MapHealthChecks("/health/ready", new HealthCheckOptions { Predicate = check => check.Tags.Contains(HealthTags.Ready) }).AllowAnonymous();

app.MapControllers();

app.Run();

// Makes the implicit Program class visible to WebApplicationFactory<Program> in the integration tests.
public partial class Program { }

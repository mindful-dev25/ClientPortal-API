using ClientPortal_API.Data.v1;
using ClientPortal_API.Services.v1;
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

// Add AppInsights
builder.Services.AddApplicationInsightsTelemetry(builder.Configuration["APPLICATIONINSIGHTS_CONNECTION_STRING"]);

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


builder.Services.AddAutoMapper(typeof(Program).Assembly);

builder.Services.AddAuthentication()
                .AddJwtBearer(o =>
                {
                    try
                    {
                        var Key = Encoding.UTF8.GetBytes(builder.Configuration["JWT:Key"]);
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


// In-Memory Caching
builder.Services.AddMemoryCache();

var app = builder.Build();

app.UseForwardedHeaders();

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

// Configure the HTTP request pipeline.

// Changing the basepath of the api to include /api/api until nginx issues are resolved
var isDev = builder.Configuration["ASPNETCORE_ENVIRONMENT"] == "Development";

if (isDev)
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
else
{
    var basePath = "/api";

    app.UseSwagger(c =>
    {
        c.PreSerializeFilters.Add((swaggerDoc, httpReq) =>
        {
            swaggerDoc.Servers = new List<OpenApiServer> { new OpenApiServer { Url = $"{httpReq.Scheme}://{httpReq.Host.Value}{basePath}" } };
        });
    });

    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/api/swagger/v1/swagger.json", "ClientPortal API");
    });
}

app.UseAuthorization();

app.MapControllers();

app.Run();

// Makes the implicit Program class visible to WebApplicationFactory<Program> in the integration tests.
public partial class Program { }

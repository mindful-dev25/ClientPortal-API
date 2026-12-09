using ClientPortal.Api.Extensions;
using ClientPortal.Application;
using ClientPortal.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

builder.Services
    .AddApplication()
    .AddInfrastructure()
    .AddLegacyFeatures(builder.Configuration);
builder.AddApi();

var app = builder.Build();
app.UseApi();
app.Run();

// Makes the implicit Program class visible to WebApplicationFactory<Program> in the integration tests.
public partial class Program { }

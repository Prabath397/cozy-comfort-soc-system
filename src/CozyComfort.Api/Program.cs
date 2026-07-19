using CozyComfort.Api.Data;
using CozyComfort.Api.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Cozy Comfort SOC API",
        Version = "v1",
        Description = "API endpoints for the Cozy Comfort service-oriented blanket ordering workflow."
    });
});
builder.Services.AddCors(options =>
{
    options.AddPolicy("ClientApps", policy =>
    {
        policy.AllowAnyHeader()
            .AllowAnyMethod()
            .AllowAnyOrigin();
    });
});

var dataProvider = builder.Configuration["DataStore:Provider"] ?? "SqlServer";
if (dataProvider.Equals("Json", StringComparison.OrdinalIgnoreCase))
{
    builder.Services.AddSingleton<IDataStore, JsonDataStore>();
}
else
{
    var connectionString = builder.Configuration.GetConnectionString("CozyComfortDb")
        ?? throw new InvalidOperationException("Connection string 'CozyComfortDb' is missing.");

    builder.Services.AddDbContextFactory<CozyComfortDbContext>(options =>
        options.UseSqlServer(connectionString));
    builder.Services.AddSingleton<IDataStore, SqlDataStore>();
}

builder.Services.AddSingleton<ICozyComfortService, CozyComfortService>();

var app = builder.Build();

app.UseCors("ClientApps");
app.UseSwagger(options =>
{
    options.RouteTemplate = "openapi/{documentName}.json";
});
app.MapScalarApiReference("/api/docs", options =>
{
    options.WithTitle("Cozy Comfort SOC API")
        .WithOpenApiRoutePattern("/openapi/{documentName}.json")
        .WithDefaultHttpClient(ScalarTarget.JavaScript, ScalarClient.Fetch);
});
app.MapControllers();
app.MapGet("/", () => Results.Redirect("/api/docs"));

app.Run();

public partial class Program
{
}

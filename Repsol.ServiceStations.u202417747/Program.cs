using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc;
using Cortex.Mediator.DependencyInjection;
using Repsol.ServiceStations.u202417747.Shared.Interfaces.REST;
using Microsoft.AspNetCore.Localization;
using Repsol.ServiceStations.u202417747.Shared.Domain.Repositories;
using Repsol.ServiceStations.u202417747.Shared.Infrastructure.Persistence;
using Repsol.ServiceStations.u202417747.Shared.Infrastructure.Persistence.Repositories;
using Repsol.ServiceStations.u202417747.Stations.Domain.Repositories;
using Repsol.ServiceStations.u202417747.Stations.Domain.Services;
using Repsol.ServiceStations.u202417747.Stations.Infrastructure.Persistence.Repositories;
using Repsol.ServiceStations.u202417747.Stations.Infrastructure.Persistence.Seeding;
using Repsol.ServiceStations.u202417747.Stations.Application.QueryServices;
using Repsol.ServiceStations.u202417747.Stations.Application.EventHandlers;
using Repsol.ServiceStations.u202417747.Stations.Application.ACL;
using Repsol.ServiceStations.u202417747.Stations.Interfaces.ACL;
using Repsol.ServiceStations.u202417747.Dispensing.Domain.Repositories;
using Repsol.ServiceStations.u202417747.Dispensing.Domain.Services;
using Repsol.ServiceStations.u202417747.Dispensing.Infrastructure.Persistence.Repositories;
using Repsol.ServiceStations.u202417747.Dispensing.Application.CommandServices;
using Repsol.ServiceStations.u202417747.Dispensing.Application.ACL;

var builder = WebApplication.CreateBuilder(args);
var connection = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Missing database connection");
builder.Services.AddDbContext<AppDbContext>(options => options
    .UseMySQL(connection)
    .UseAsyncSeeding(async (context, _, cancellationToken) =>
        await FuelPumpStationSeeder.SeedAsync((AppDbContext)context, cancellationToken)));
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
builder.Services.AddScoped<IFuelPumpStationRepository, FuelPumpStationRepository>();
builder.Services.AddScoped<IFuelPumpStationQueryService, FuelPumpStationQueryService>();
builder.Services.AddCortexMediator([typeof(Program)]);
builder.Services.AddScoped<IStationsContextFacade, StationsContextFacade>();
builder.Services.AddScoped<ExternalStationsService>();
builder.Services.AddScoped<IFuelDispenseEventRepository, FuelDispenseEventRepository>();
builder.Services.AddScoped<IFuelDispenseEventCommandService, FuelDispenseEventCommandService>();
builder.Services.AddControllers().ConfigureApiBehaviorOptions(options =>
{
    options.InvalidModelStateResponseFactory = _ => new BadRequestObjectResult(
        new { message = ResponseMessages.Localize("Invalid request body") });
});
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<ApiExceptionHandler>();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    var xmlPath = Path.Combine(AppContext.BaseDirectory, "Repsol.ServiceStations.u202417747.xml");
    if (File.Exists(xmlPath)) options.IncludeXmlComments(xmlPath);
});
builder.Services.AddLocalization();

var app = builder.Build();
app.UseRequestLocalization(new RequestLocalizationOptions()
    .SetDefaultCulture("en-US")
    .AddSupportedCultures("en", "en-US", "es", "es-PE")
    .AddSupportedUICultures("en", "en-US", "es", "es-PE"));
app.UseExceptionHandler();
app.UseSwagger();
app.UseSwaggerUI();
app.MapControllers();
await using (var scope = app.Services.CreateAsyncScope())
{
    var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    await context.Database.EnsureCreatedAsync();
}
await app.RunAsync();

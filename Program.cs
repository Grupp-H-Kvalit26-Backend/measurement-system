using MeasurementServices.Api.Modules.Endpoints;
using MeasurementServices.Api.Modules.InsideHumidityModule.Endpoints;
using MeasurementServices.Api.Modules.InsideHumidityModule.Repositories;
using MeasurementServices.Api.Modules.InsideHumidityModule.Services;
using MeasurementServices.Api.Modules.InsideTemperatureModule.Endpoints;
using MeasurementServices.Api.Modules.OutsideTemperatureModule.Endpoints;
using MeasurementServices.Api.Modules.OutsideTemperatureModule.Repositories;
using MeasurementServices.Api.Modules.OutsideTemperatureModule.Services;
using MeasurementServices.Api.Modules.Repository;
using static MeasurementServices.Api.Modules.Services.InsideTemperatureServices;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddValidation();
builder.Services.AddOpenApi();
builder.Services.AddAuthorization();

builder.Services.AddSingleton<InsideTemperatureRepository>();
builder.Services.AddScoped<InsideTemperatureService>();

builder.Services.AddSingleton<InsideHumidityRepository>();
builder.Services.AddScoped<InsideHumidityService>();

builder.Services.AddSingleton<OutsideTemperatureRepository>();
builder.Services.AddScoped<OutsideTemperatureService>();


builder.Services.AddCors(x =>
{
    x.AddDefaultPolicy(policy =>
    {
        policy.AllowAnyOrigin();
        policy.AllowAnyMethod();
        policy.AllowAnyHeader();
    });

});

var app = builder.Build();

app.UseHttpsRedirection();
app.UseCors();
app.UseAuthorization();
app.MapOpenApi();

app.MapInsideHumidityEndpoints();
app.MapInsTemperatureEndpoints();
app.MapOutsideTemperatureEndpoints();
app.MapOutsideTemperatureDashboardEndpoints();

app.MapDashboardEndpoints();

app.Run();
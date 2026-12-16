using MeasurementServices.Api.Modules.InsideTemperatureModule.Models;
using MeasurementServices.Api.Modules.InsideTemperatureModule.Services;

namespace MeasurementServices.Api.Modules.InsideTemperatureModule.Endpoints
{
    public static class InsideMeasurementEndpoints
    {
        public static void MapInsTemperatureEndpoints(this IEndpointRouteBuilder app)
        {
            var group = app.MapGroup("/api/measurements/inside/temperature");

            // POST - Ta emot inomhustemperatur
            group.MapPost("/", (InsideTemperatureMeasurement measurement, InsideTemperatureService service) =>
            {
                service.AddMeasurement(measurement);
                return Results.Ok(measurement);
            });

            // GET - Hämta senaste inomhustemperaturen
            group.MapGet("/", (InsideTemperatureService service) =>
            {
                var measurement = service.GetLatestMeasurement();

                if (measurement == null)
                {
                    return Results.NotFound();
                }

                return Results.Ok(measurement);
            });
        }
    }
}

    

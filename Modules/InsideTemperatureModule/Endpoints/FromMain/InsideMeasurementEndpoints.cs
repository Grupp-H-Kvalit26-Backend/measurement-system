
using MeasurmentServices.Api.Modules.Models;
using static MeasurmentServices.Api.Modules.Services.InsideTemperatureServices;


namespace MeasurmentServices.Api.Modules.Endpoints
{
    public static class InsideMeasurementEndpoints
    {
        public static void MapInsTemperatureEndpoints(this IEndpointRouteBuilder app)
        {
            var group = app.MapGroup("/api/measurements/inside/temperature");

            // POST - Ta emot inomhustemperatur
            group.MapPost("/", (InsideTemperatureMeasurement measurement,
                InsideTemperatureService service) =>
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

    

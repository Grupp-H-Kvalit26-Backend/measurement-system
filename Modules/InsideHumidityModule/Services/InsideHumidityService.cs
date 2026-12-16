using MeasurementServices.Api.Modules.InsideHumidityModule.Models;
using MeasurementServices.Api.Modules.InsideHumidityModule.Repositories;

namespace MeasurementServices.Api.Modules.InsideHumidityModule.Services
{
    public class InsideHumidityService(InsideHumidityRepository repository)
    {
        private readonly InsideHumidityRepository _repository = repository;

        public bool IsValid(InsideHumidityMeasurement measurement)
        {
            if (measurement == null)
                return false;

            // BUG NEED TO BE FIXED
            //if (!double.IsFinite(measurement.Value))
            //    return false;

            if (measurement.Value < 0 || measurement.Value > 100)
                return false;

            if (measurement.Unit != "%")
                return false;

            if (measurement.Type != "humidity")
                return false;

            if (measurement.Location != "inside")
                return false;

            if (string.IsNullOrWhiteSpace(measurement.DeviceId))
                return false;

            if (measurement.Timestamp == default)
                return false;

            return true;
        }

        public bool AddMeasurement(InsideHumidityMeasurement measurement)
        {
            if (!IsValid(measurement))
                return false;

            _repository.Add(measurement);
            return true;
        }

        public InsideHumidityMeasurement? GetLatestMeasurement()
        {
            return _repository.GetLatest();
        }
    }
}
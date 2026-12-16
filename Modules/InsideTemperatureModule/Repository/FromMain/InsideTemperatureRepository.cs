using MeasurmentServices.Api.Modules.Models;


namespace MeasurmentServices.Api.Modules.Repository
{
        public class InsideTemperatureRepository
        {
        private readonly List<InsideTemperatureMeasurement> _measurements = [];

            public void Add(InsideTemperatureMeasurement measurement)
            {
                _measurements.Add(measurement);
            }

        public List<InsideTemperatureMeasurement> GetAll() => _measurements;

        public InsideTemperatureMeasurement? GetLatest()
            {
                return _measurements
                    .OrderByDescending(m => m.Timestamp)
                    .FirstOrDefault();
            }
        }
    }

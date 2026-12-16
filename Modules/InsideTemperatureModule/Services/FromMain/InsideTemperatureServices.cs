
using MeasurmentServices.Api.Modules.Repository;
using MeasurmentServices.Api.Modules.Models;



namespace MeasurmentServices.Api.Modules.Services
{
    public class InsideTemperatureServices
    {
        public class InsideTemperatureService(InsideTemperatureRepository repository)
        {
            private readonly InsideTemperatureRepository _repository = repository;

            public void AddMeasurement(InsideTemperatureMeasurement measurement)
            {
                _repository.Add(measurement);
            }

            public InsideTemperatureMeasurement? GetLatestMeasurement()
            {
                return _repository.GetLatest();
            }
        }
    }

}


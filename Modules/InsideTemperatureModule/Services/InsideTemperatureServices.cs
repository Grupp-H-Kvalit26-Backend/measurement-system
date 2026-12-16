using MeasurementServices.Api.Modules.InsideTemperatureModule.Models;
using MeasurementServices.Api.Modules.InsideTemperatureModule.Repository;



namespace MeasurementServices.Api.Modules.InsideTemperatureModule.Services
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


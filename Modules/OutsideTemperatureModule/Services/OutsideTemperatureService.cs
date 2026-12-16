
using System;
using System.Globalization;
using System.Text.RegularExpressions;
using MeasurementServices.Api.Modules.OutsideTemperatureModule.Models;
using MeasurementServices.Api.Modules.OutsideTemperatureModule.Repositories;

namespace MeasurementServices.Api.Modules.OutsideTemperatureModule.Services
{
    public class OutsideTemperatureService
    {
        private readonly OutsideTemperatureRepository _repository;

        public OutsideTemperatureService(OutsideTemperatureRepository repository)
        {
            _repository = repository;
        }

        // Validerar inkommande mätning
        public string? ValidateMeasurement(OutsideTemperatureMeasurement measurement)
        {
            if (string.IsNullOrWhiteSpace(measurement.DeviceId))
            {
                return "DeviceId får inte vara tomt.";
            }

            if (measurement.Unit != "°C")
            {
                return "Enheten måste vara °C.";
            }

            if (string.IsNullOrWhiteSpace(measurement.Timestamp))
            {
                return "Timestamp måste anges.";
            }

            // Kontrollera att tidsstämpeln innehåller tidszon
            bool hasTimeZone = Regex.IsMatch(
                measurement.Timestamp,
                @"(Z|[+-]\d{2}:\d{2})$",
                RegexOptions.IgnoreCase);

            if (!hasTimeZone)
            {
                return "Timestamp måste innehålla en tidszon, till exempel +01:00 eller Z.";
            }

            // Kontrollera att datum och tid är giltiga
            if (!DateTimeOffset.TryParse(
                measurement.Timestamp,
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out _))
            {
                return "Timestamp har ett ogiltigt datum- eller tidsformat.";
            }

            return null;
        }

        public void AddMeasurement(OutsideTemperatureMeasurement measurement)
        {
            _repository.Add(measurement);
        }

        public OutsideTemperatureMeasurement? GetLatestMeasurement()
        {
            return _repository.GetLatest();
        }
    }
}

using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using MeasurementServices.Api.Modules.OutsideTemperatureModule.Models;

namespace MeasurementServices.Api.Modules.OutsideTemperatureModule.Repositories
{
    public class OutsideTemperatureRepository
    {
        private readonly List<OutsideTemperatureMeasurement> _measurements = new();

        public void Add(OutsideTemperatureMeasurement measurement)
        {
            _measurements.Add(measurement);
        }

        public List<OutsideTemperatureMeasurement> GetAll()
        {
            return _measurements;
        }

        public OutsideTemperatureMeasurement? GetLatest()
        {
            return _measurements
                .OrderByDescending(m =>
                    DateTimeOffset.Parse(
                        m.Timestamp,
                        CultureInfo.InvariantCulture))
                .FirstOrDefault();
        }
    }
}

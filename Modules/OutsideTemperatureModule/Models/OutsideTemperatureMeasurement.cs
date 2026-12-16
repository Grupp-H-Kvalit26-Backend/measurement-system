
using System; 

namespace MeasurementServices.Api.Modules.OutsideTemperatureModule.Models

{
    public class OutsideTemperatureMeasurement
    {
        public string DeviceId { get; set; } = string.Empty;
        public string Type { get; set; } = string.Empty;

        public string Location { get; set; } = string.Empty;

        public decimal Value { get; set; }

        public string Unit { get; set; } = string.Empty;

        public string Timestamp { get; set; } = string.Empty;



    }
}

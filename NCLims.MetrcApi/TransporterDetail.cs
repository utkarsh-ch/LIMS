
namespace NCLims.MetrcApi
{
    public class TransporterDetail
    {
        public string DriverName { get; set; }
        public string DriverOccupationalLicenseNumber { get; set; }
        public string DriverVehicleLicenseNumber { get; set; }
        public string? DriverLayoverLeg { get; set; }
        public string VehicleMake { get; set; }
        public string VehicleModel { get; set; }
        public string VehicleLicensePlateNumber { get; set; }
        public DateTime? ActualDriverStartDateTime { get; set; }
    }
}

using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NCLims.Models
{
    public class TransferMetrc 
    {
        public TransferMetrc()
        {
            this.TransferPackages = new List<TransferPackageMetrc>();
        }

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }
        public int TransferId { get; set; }
        public int? ManifestId { get; set; }
        public string ManifestNumber { get; set; }
        public string ShipmentLicenseType { get; set; }
        public string ShipperFacilityLicenseNumber { get; set; }
        public string ShipperFacilityName { get; set; }
        public string Name { get; set; }
        public string TransporterFacilityLicenseNumber { get; set; }
        public string TransporterFacilityName { get; set; }
        public string DriverName { get; set; }
        public string DriverOccupationalLicenseNumber { get; set; }
        public string DriverVehicleLicenseNumber { get; set; }
        public string VehicleMake { get; set; }
        public string VehicleModel { get; set; }
        public string VehicleLicensePlateNumber { get; set; }
        public int DeliveryCount { get; set; }
        public int ReceivedDeliveryCount { get; set; }
        public int PackageCount { get; set; }
        public int ReceivedPackageCount { get; set; }
        public bool ContainsPlantPackage { get; set; }
        public bool ContainsProductPackage { get; set; }
        public bool ContainsTradeSample { get; set; }
        public bool ContainsDonation { get; set; }
        public bool ContainsTestingSample { get; set; }
        public bool ContainsProductRequiresRemediation { get; set; }
        public bool ContainsRemediatedProductPackage { get; set; }
        public string CreatedDateTime { get; set; }
        public string CreatedByUserName { get; set; }
        public string LastModified { get; set; }
        public int DeliveryId { get; set; }
        public string RecipientFacilityLicenseNumber { get; set; }
        public string RecipientFacilityName { get; set; }
        public string ShipmentTypeName { get; set; }
        public string ShipmentTransactionType { get; set; }
        public string EstimatedDepartureDateTime { get; set; }
        public string ActualDepartureDateTime { get; set; }
        public string EstimatedArrivalDateTime { get; set; }
        public string ActualArrivalDateTime { get; set; }
        public int DeliveryPackageCount { get; set; }
        public int DeliveryReceivedPackageCount { get; set; }
        public string ReceivedDateTime { get; set; }
        public string EstimatedReturnDepartureDateTime { get; set; }
        public string ActualReturnDepartureDateTime { get; set; }
        public string EstimatedReturnArrivalDateTime { get; set; }
        public string ActualReturnArrivalDateTime { get; set; }
        public TransferMetrcStatusEnum Status { get; set; }
        public DateTime CreatedOn { get; set; }
        public int LabId { get; set; }
        public virtual ICollection<TransferPackageMetrc> TransferPackages { get; set; }
        public virtual Manifest Manifest { get; set; }
        public virtual Lab Lab { get; set; }
        public virtual ICollection<TransferMetrcTransporterDetails> TransporterDetails { get; set; } = new List<TransferMetrcTransporterDetails>();
    }
    public enum TransferMetrcStatusEnum : int
    {
        InTransit = 1,
        Received = 2
    }
}

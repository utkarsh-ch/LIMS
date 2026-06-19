//using NCLims.Models;
//using NCLims.Models.Enums;
//using Swashbuckle.AspNetCore.Annotations;
//using System;
//using System.Collections.Generic;
//using System.ComponentModel.DataAnnotations;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace NCLims.ClientApiBusiness.ResponseModels
//{
//    public class ReplicateRequestResponse
//    {
//        [SwaggerSchema(Description = "Unique identifier for the replicate request.")]
//        public int Id { get; set; }

//        [SwaggerSchema(Description = "Identifier for the associated sample panel.")]
//        public int SampleAssayId { get; set; }

//        [SwaggerSchema(Description = "Identifier for the user making the request.")]
//        public int UserId { get; set; }

//        [SwaggerSchema(Description = "Number of replicates requested.")]
//        public int Replicates { get; set; }

//        [SwaggerSchema(Description = "The date and time when the replicate request was made.")]
//        public DateTime RequestDateTime { get; set; }

//        [SwaggerSchema(Description = "The current status of the replicate request.")]
//        public ReplicateRequestStatus Status { get; set; }

//        [SwaggerSchema(Description = "Indicates if the request is marked as a rush reanalysis.")]
//        public bool ReanalysisRushRequestFlag { get; set; }

//        [SwaggerSchema(Description = "Indicates if the request originated from a manifest.")]
//        public bool FromManifest { get; set; }

//        [SwaggerSchema(Description = "The desired goal time for the replicate request.")]
//        public DateTime? GoalTime { get; set; }

//        [SwaggerSchema(Description = "The estimated time of arrival for the replicate request.")]
//        public DateTime? ETA { get; set; }

//        [SwaggerSchema(Description = "Additional notes or comments about the replicate request.")]
//        public string Notes { get; set; }
//    }


//    public class ReplicateRequestListResponse
//    {
//        [SwaggerSchema(Description = "Unique identifier for the replicate request.")]
//        public int ReplicateRequestId { get; set; }

//        [SwaggerSchema(Description = "Identifier for the associated sample panel.")]
//        public int SampleAssayId { get; set; }

//        [SwaggerSchema(Description = "The current status of the replicate request.")]
//        public ReplicateRequestStatus Status { get; set; }

//        [SwaggerSchema(Description = "Unique identifier assigned by Confident Cannabis.")]
//        public string ConfidentCannabisId { get; set; }

//        [SwaggerSchema(Description = "The name of the client who submitted the request.")]
//        public string ClientName { get; set; }

//        [SwaggerSchema(Description = "Laboratory's internal sample number.")]
//        public int LabSampleNr { get; set; }

//        [SwaggerSchema(Description = "The Metrc package number associated with the request.")]
//        public string MetrcPackageNr { get; set; }

//        [SwaggerSchema(Description = "The brand of the item being tested.")]
//        public string ItemBrand { get; set; }

//        [SwaggerSchema(Description = "Source package number associated with the request.")]
//        public string SourcePackageNr { get; set; }

//        [SwaggerSchema(Description = "The name of the user who made the request.")]
//        public string RequestedBy { get; set; }

//        [SwaggerSchema(Description = "The date and time when the request was made.")]
//        public DateTime RequestedDateTime { get; set; }

//        [SwaggerSchema(Description = "Number of replicates requested for reanalysis.")]
//        public int ReanalysisReps { get; set; }

//        [SwaggerSchema(Description = "Additional notes or comments associated with the request.")]
//        public string Notes { get; set; }
//    }

//    public static class ReplicateRequestModelDtoExtensions
//    {
//        public static IQueryable<ReplicateRequestListResponse> ProjectToReplicateRequestListDtos(
//        this IQueryable<ReplicateRequest> replicateRequests)
//        {
//            var ret = replicateRequests
//                .Where(s => !s.Deleted)
//                .Select(s => new ReplicateRequestListResponse
//                {
//                    ClientName = s.SampleAssay.Sample.Manifest.ClientStateLicense.Client.Name,
//                    ConfidentCannabisId = s.SampleAssay.Sample.ConfidentCannabisId,
//                    LabSampleNr = s.SampleAssay.Sample.LabSampleNr,
//                    MetrcPackageNr = s.SampleAssay.Sample.MetrcPackageNr,
//                    SourcePackageNr = s.SampleAssay.Sample.SourcePackageNr,
//                    ItemBrand = s.SampleAssay.Sample.ItemBrand,
//                    SampleAssayId = s.SampleAssay.Id,
//                    Notes = s.Notes,
//                    ReanalysisReps = s.Replicates,
//                    ReplicateRequestId = s.Id,
//                    RequestedBy = s.User.FirstName + " " + s.User.LastName,
//                    RequestedDateTime = s.RequestDateTime,
//                    Status = s.Status
//                });

//            return ret;
//        }


//    }
//}

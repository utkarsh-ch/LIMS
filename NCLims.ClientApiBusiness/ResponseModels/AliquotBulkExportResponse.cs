
namespace NCLims.ClientApiBusiness.ResponseModels
{
    public class AliquotBulkExportResponse
    {
        public int TotalRecords { get; set; }
        public List<AliquotResultResponse> Samples { get; set; } = new List<AliquotResultResponse>();
    }
}

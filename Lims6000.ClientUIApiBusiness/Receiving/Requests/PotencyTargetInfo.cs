namespace Lims6000.ClientUIApiBusiness.Receiving.Requests
{
    public class PotencyTargetInfo
    {
        public int AnalyteId { get; set; }
        public float? PotencyTargetLow { get; set; }
        public float? PotencyTargetHigh { get; set; }
    }
}
namespace Lims6000.ClientUIApiBusiness.Responses.Common
{
    /// <summary>
    /// DTO for lab information used across different reporters
    /// </summary>
    public class LabInfoDto
    {
        public int LabId { get; set; }
        public string LabName { get; set; } = string.Empty;
        public string StateAbbreviation { get; set; } = string.Empty;
    }
}
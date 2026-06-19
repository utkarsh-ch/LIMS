using System;

namespace Lims6000.ClientUIApiBusiness.Admin.Responses.Navigation
{
    /// <summary>
    /// DTO for navigation batch SOPs used by React navigation controller
    /// </summary>
    public class NavBatchSopDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Sop { get; set; } = string.Empty;
        public string DisplayName => $"{Sop} - {Name}";
        public string Url { get; set; } = string.Empty;

        public static NavBatchSopDto Create(int id, string name, string sop, string uriPrefix)
        {
            return new NavBatchSopDto
            {
                Id = id,
                Name = name,
                Sop = sop,
                Url = $"{uriPrefix}/{id}"
            };
        }
    }
}
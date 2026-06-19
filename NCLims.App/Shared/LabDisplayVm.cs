using NCLims.Models;
using System.Collections.Generic;
using System.Linq;

namespace NCLims.App.Shared
{
    public class LabDisplayVm
    {
        public int Id { get; set; }
        public int LabId { get; set; }
        public string Name { get; set; }
    }
    public static class LabDisplayVmExtension
    {
        public static List<LabDisplayVm> ProjectToLabDisplayVm(this List<UserLab> userLabs)
        {
            var ret = userLabs.Select(userLab => new LabDisplayVm
            {
                Id = userLab.Id,
                LabId = userLab.LabId,
                Name = userLab.Lab.Name,
            }).ToList();

            return ret;
        }
    }
}

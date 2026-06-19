using System.ComponentModel.DataAnnotations;
using System.Linq;
using NCLims.Models;

namespace NCLims.Business.Lims6000.LabAssets
{
    public class InstrumentTypeVm : InstrumentBaseVm
    {
        [Required]
        public string Name { get; set; }
        public static IQueryable<InstrumentTypeVm> ProjectToInstrumentTypeVm(IQueryable<InstrumentType> query)
        {
            var ret = query
                .Select(q => new InstrumentTypeVm
                {
                    Id = q.Id,
                    Active = q.Active,
                    Name = q.Name
                });
            return ret;
        }

    }
}

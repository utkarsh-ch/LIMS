using System;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using NCLims.Models;

namespace NCLims.Business.Lims6000.LabAssets
{
    public class InstrumentVm : InstrumentBaseVm
    {
        public Guid UniqueId { get; set; }
        [Required]
        [StringLength(150)]
        public string Name { get; set; }
        [Required]
        public int InstrumentTypeId { get; set; }
        public DateTime? LastPM { get; set; }
        public DateTime? NextPm { get; set; }
        public bool OutOfService { get; set; }
        public bool IsNew { get; set; }
        public void UpdateInstrument(Instrument model)
        {
            model.Name = Name;
            model.InstrumentTypeId = InstrumentTypeId;
            model.LastPM = LastPM;
            model.NextPm = NextPm;
            model.OutOfService = OutOfService;
        }
        public static IQueryable<InstrumentVm> ProjectToInstrumentVm(IQueryable<Instrument> query)
        {
            var ret = query
                .Select(q => new InstrumentVm
                {
                    Id = q.Id,
                    Active = q.Active,
                    Name = q.Name,
                    InstrumentTypeId = q.InstrumentTypeId,
                    LastPM = q.LastPM,
                    NextPm = q.NextPm,
                    OutOfService = q.OutOfService,
                    IsNew = false
                });
            return ret;
        }
    }
}

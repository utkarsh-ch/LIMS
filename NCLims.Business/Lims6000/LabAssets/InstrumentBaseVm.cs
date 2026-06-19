namespace NCLims.Business.Lims6000.LabAssets
{
    public abstract class InstrumentBaseVm
    {
        public int Id { get; set; }
        public bool Active { get; set; } = true;
    }
}

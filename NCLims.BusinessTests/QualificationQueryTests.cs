namespace NCLims.BusinessTests;

public class QualificationQueryTests
{
    //[Theory]
    //public void QueryReturnsRowWithAllNulls()
    //{
    //    var rows = new[]
    //    {
    //        new QualifiedRow {Id = 1, IT = null, IC = null, LT = null, TC = null},
    //    };
    //}
}

public class QualifiedRow
{
    public int Id { get; set; }
    public int? IT { get; set; }
    public int? IC { get; set; }
    public int? LT { get; set; }
    public int? TC { get; set; }
    public int? OC { get; set; }
}
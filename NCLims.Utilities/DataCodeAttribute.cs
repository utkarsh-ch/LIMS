using System;

namespace NCLims.Utilities;

[AttributeUsage(AttributeTargets.Field)]
public class DataCodeAttribute : Attribute
{
    public static readonly DataCodeAttribute Default = new DataCodeAttribute();

    protected string DataCodeValue { get; set; }
    public virtual string DataCode => DataCodeValue;

    public DataCodeAttribute() : this(string.Empty)
    {
    }

    public DataCodeAttribute(string datacode)
    {
        DataCodeValue = datacode;
    }

    public override bool Equals(object obj)
    {
        if (obj == this)
            return true;

        return obj is DataCodeAttribute other && other.DataCode == DataCode;
    }

    public override int GetHashCode() => DataCode?.GetHashCode() ?? 0;

    public override bool IsDefaultAttribute() => Equals(Default);
}
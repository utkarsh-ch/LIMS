namespace NCLims.Models;

public interface INamedModel
{ 
    public int Id { get; set; }
    public string Name { get; set; }
}
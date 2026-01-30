public class Project
{
     public int Id{get;set;}
    public string Name {get;set;}=null!;
    public string Description {get;set;}=null!;
    public DateTime StartDate{get;set;}=DateTime.UtcNow;
    public DateTime? EndDate{get;set;}
    public List<Tassk> Tassks{get;set;}=[];
}
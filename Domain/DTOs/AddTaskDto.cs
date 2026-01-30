public class AddTaskDto
{
     public int ProjectId{get;set;}
     public int UserId{get;set;}
    public string Title {get;set;}=null!;
    public string Description {get;set;}=null!;
}
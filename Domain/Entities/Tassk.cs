public class Tassk
{
     public int Id{get;set;}
     public int ProjectId{get;set;}
     public int UserId{get;set;}
    public string Title {get;set;}=null!;
    public string Description {get;set;}=null!;
     public DateTime DueDate{get;set;}=DateTime.UtcNow;
      public List<TaskAssignment> TaskAssignments{get;set;}=[];
      public User? User{get;set;}
}
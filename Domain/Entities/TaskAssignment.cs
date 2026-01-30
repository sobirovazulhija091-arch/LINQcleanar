public class TaskAssignment
{
     public int Id{get;set;}   
     public int TaskId{get;set;}
     public int UserId{get;set;}
     public DateTime AssignedDate {get;set;}=DateTime.UtcNow;
     public Tassk? Tassk{get;set;}
     public User? User{get;set;}
}
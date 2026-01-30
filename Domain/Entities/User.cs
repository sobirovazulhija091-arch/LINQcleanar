public class User
{
    public int Id{get;set;}
    public string Name{get;set;}=null!;
    public string Email {get;set;}=null!;
     public DateTime RegistrationDate{get;set;}=DateTime.UtcNow;
      public List<Tassk> Tassks{get;set;}=[];
        public List<TaskAssignment> TaskAssignments{get;set;}=[];
}
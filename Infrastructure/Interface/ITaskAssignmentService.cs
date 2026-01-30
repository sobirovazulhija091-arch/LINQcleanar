public interface ITaskAssignmentService
{
     Task<Response<string>> AddAsync(AddTaskAssignmentDto taskasDto);
     Task<Response<string>>  DeleteAsync(int taskasid);
     Task<Response<string>> UpdateAsync(int taskasid,UpdateTaskAssignmentDto taskasDto);
     Task<Response<List<TaskAssignment>>> GetAssignmentsByUser(int taskasid);
    Task<Response<List<TaskAssignment>>>  GetAssignmentsByTask(int taskasid);
     Task<Response<List<TaskAssignment>>> GetAsync();
}
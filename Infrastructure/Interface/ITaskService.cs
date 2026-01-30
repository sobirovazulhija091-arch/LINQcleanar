public interface ITaskService
{
     Task<Response<string>> AddAsync(AddTaskDto taskDto);
     Task<Response<string>>  DeleteAsync(int taskid);
     Task<Response<string>> UpdateAsync(int taskid,UpdateTaskDto taskDto);
     Task<Response<List<Tassk>>>  GetTasksByProject(int taskid);
     //  Task<Response<List<Tassk>>>  GetTasksDueSoon(int taskid);

     Task<Response<List<Tassk>>>  GetTasksByUser(int taskid);

     Task<Response<List<Tassk>>>  GetAsync();
}
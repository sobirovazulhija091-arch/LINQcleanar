using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class TaskController(ITaskService taskService):ControllerBase
{
    [HttpPost]
     public async Task<Response<string>> AddAsync(AddTaskDto taskDto)
    {
        return await taskService.AddAsync(taskDto);
    }
    [HttpDelete]
     public async Task<Response<string>>  DeleteAsync(int taskid)
      {
        return await taskService.DeleteAsync(taskid);
     }
     [HttpPut]
     public async Task<Response<string>> UpdateAsync(int taskid,UpdateTaskDto taskDto)
      {
        return await taskService.UpdateAsync(taskid,taskDto);
    }
    [HttpGet("taskid project")]
     public async  Task<Response<List<Tassk>>>  GetTasksByProject(int taskid)
      {
        return await taskService.GetTasksByProject(taskid);
     }
      [HttpGet("taskid user")]
     public async  Task<Response<List<Tassk>>>  GetTasksByUser(int taskid)
      {
        return await taskService.GetTasksByUser(taskid);
     }
      // [HttpGet("taskid")]
    //  public async  Task<Response<List<Tassk>>>  GetTasksDueSoon(int taskid)
    //   {
    //     return await taskService.GetTasksDueSoon(taskid);
    //  }
     [HttpGet]
     public async Task<Response<List<Tassk>>>  GetAsync()
      {
        return await taskService.GetAsync();
    }
}
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class TaskAssignmentController(ITaskAssignmentService taskAssignmentService):ControllerBase
{
     [HttpPost]
    public async Task<Response<string>> AddAsync(AddTaskAssignmentDto taskasDto)
    {
        return await taskAssignmentService.AddAsync(taskasDto);
    }
    [HttpDelete]
    public async Task<Response<string>>  DeleteAsync(int taskasid)
    {
        return await taskAssignmentService.DeleteAsync(taskasid);
    }
    [HttpPut]
    public async Task<Response<string>> UpdateAsync(int taskasid,UpdateTaskAssignmentDto taskasDto)
    {
        return await taskAssignmentService.UpdateAsync(taskasid,taskasDto);
    }
    [HttpGet("taskid")]
    public async Task<Response<List<TaskAssignment>>>  GetAssignmentsByUser(int taskasid)
    {
        return await taskAssignmentService.GetAssignmentsByUser(taskasid);
    }
    [HttpGet("taskid task")]
    public async Task<Response<List<TaskAssignment>>> GetAssignmentsByTask(int taskasid)
    {
        return await taskAssignmentService.GetAssignmentsByTask(taskasid);
    }
    [HttpGet]
    public async Task<Response<List<TaskAssignment>>> GetAsync()
    {
        return await taskAssignmentService.GetAsync();
    }
}
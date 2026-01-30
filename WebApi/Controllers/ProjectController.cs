using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller];")]
public class ProjectController(IProjectService projectService):ControllerBase
{
    [HttpPost]
    public async Task<Response<string>> AddAsync(AddProjectDto projectDto)
    {
        return await projectService.AddAsync(projectDto);
    }
    [HttpDelete]
    public async Task<Response<string>>  DeleteAsync(int projectid)
    {
         return await projectService.DeleteAsync(projectid);
    }
    [HttpPut]
    public async Task<Response<string>> UpdateAsync(int projectid,UpdateProjectDto projectDto)
    {
         return await projectService.UpdateAsync(projectid,projectDto);
    }
//     [HttpGet("projectid")]
//     public async Task<Response<Project>>  GetProjectsWithMostTasks(int projectid)
//     {
//          return await projectService.GetProjectsWithMostTasks(projectid);
//     }
    [HttpGet]
    public async Task<Response<List<Project>>> GetAsync()
    {
         return await projectService.GetAsync();
    }
}
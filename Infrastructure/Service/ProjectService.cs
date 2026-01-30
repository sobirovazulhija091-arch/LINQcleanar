using System.Security.Cryptography.X509Certificates;
using System.Net;
using Microsoft.EntityFrameworkCore;
public class ProjectService(ApplicationDbcontext dbcontext) : IProjectService
{
    private readonly ApplicationDbcontext context = dbcontext;


    public async Task<Response<string>> AddAsync(AddProjectDto projectDto)
    {
       var project = new Project
       {
         Name = projectDto.Name,
          Description=projectDto.Description,
          EndDate=projectDto.EndDate   
       };
       await context.AddAsync(project);
         await context.SaveChangesAsync();
      return  new Response<string>(HttpStatusCode.OK,"Ok");
    }

    public async Task<Response<string>> DeleteAsync(int projectid)
    {
       var res = await context.TaskAssignments.FindAsync(projectid);
          context.TaskAssignments.Remove(res);
            await context.SaveChangesAsync();
        return new Response<string>(HttpStatusCode.OK,"ok");
    }

    public async Task<Response<List<Project>>> GetAsync()
    {
      return new Response<List<Project>>(HttpStatusCode.OK,"ok",await context.Projects.ToListAsync());

    }

    // public async Task<Response<Project>> GetProjectsWithMostTasks(int projectid)
    // { 
    // }
    public async Task<Response<string>> UpdateAsync(int projectid, UpdateProjectDto projectDto)
    {
         var res  = await context.Projects.FindAsync(projectid);
          res.Name = projectDto.Name;
          res.Description=projectDto.Description;
           await context.SaveChangesAsync();
        return new Response<string>(HttpStatusCode.OK,"ok");
;   
    }
}
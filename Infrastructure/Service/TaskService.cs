using System.Security.Cryptography.X509Certificates;
using System.Net;
using Microsoft.EntityFrameworkCore;
public class TaskService(ApplicationDbcontext dbcontext) : ITaskService
{
    private readonly ApplicationDbcontext context = dbcontext;

    public async Task<Response<string>> AddAsync(AddTaskDto taskDto)
    {
        var task = new Tassk
        { 
            Description=taskDto.Description,
            Title=taskDto.Title,
            ProjectId=taskDto.ProjectId,
            UserId = taskDto.UserId
        };
        await context.AddAsync(task);
        await context.SaveChangesAsync();
        return  new Response<string>(HttpStatusCode.OK,"Ok");
    }

    public async Task<Response<string>> DeleteAsync(int taskid)
    {
        var res = await context.Tassks.FindAsync(taskid);
         context.Tassks.Remove(res);
         await context.SaveChangesAsync();
         return new Response<string>(HttpStatusCode.OK,"ok");
    }

    public async Task<Response<List<Tassk>>> GetAsync()
    {
         return new Response<List<Tassk>>(HttpStatusCode.OK,"ok" , await context.Tassks.ToListAsync() );
    }         

    public async Task<Response<List<Tassk>>> GetTasksByProject(int taskid)
    {
       var tasks =  context.Tassks.Where(x => x.ProjectId == taskid).ToListAsync();
       return new Response<List<Tassk>>(HttpStatusCode.OK,"ok", await tasks);
    }

    public async Task<Response<List<Tassk>>> GetTasksByUser(int taskid)
    {
        var tasks =  context.Tassks.Where(x => x.UserId == taskid).ToListAsync();
       return new Response<List<Tassk>>(HttpStatusCode.OK,"ok", await tasks);
    }

    // public async Task<Response<Tassk>> GetTasksDueSoon(int taskid)
    // {
    //     var res =  context.Tassks.Where(x=>x.Id==taskid).Select(x=>x.DueDate);
    //     return new Response<Tassk>(HttpStatusCode.OK,"ok", res)
    // }

    public async Task<Response<string>> UpdateAsync(int taskid,UpdateTaskDto taskDto)
    {
        var up = await context.Tassks.FindAsync(taskid);
        up.Description=taskDto.Description;
           up.Title=taskDto.Title;
            up.ProjectId=taskDto.ProjectId;
            up.UserId = taskDto.UserId;
          await context.SaveChangesAsync();
        return new Response<string>(HttpStatusCode.OK,"ok");
    }

}
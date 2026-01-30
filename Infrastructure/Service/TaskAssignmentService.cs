using System.Security.Cryptography.X509Certificates;
using System.Net;
using Microsoft.EntityFrameworkCore;
public class TaskAssignmentService(ApplicationDbcontext dbcontext) : ITaskAssignmentService
{
    private readonly ApplicationDbcontext context = dbcontext;

    public async Task<Response<string>> AddAsync(AddTaskAssignmentDto taskasDto)
    {
        var taskas =  new TaskAssignment
        {
            TaskId=taskasDto.TaskId,
            UserId=taskasDto.UserId
        };
         await context.AddAsync(taskasDto);
         await context.SaveChangesAsync();
      return  new Response<string>(HttpStatusCode.OK,"Ok");
    }

    public async Task<Response<string>> DeleteAsync(int taskasid)
    {
        var res = await context.TaskAssignments.FindAsync(taskasid);
          context.TaskAssignments.Remove(res);
            await context.SaveChangesAsync();
        return new Response<string>(HttpStatusCode.OK,"ok");
    }

    public async Task<Response<List<TaskAssignment>>> GetAssignmentsByTask(int taskasid)
    {
         var taskas = context.TaskAssignments.Where(x=>x.TaskId==taskasid).ToListAsync();
         return new Response<List<TaskAssignment>>(HttpStatusCode.OK,"ok", await taskas);
    }

    public async Task<Response<List<TaskAssignment>>> GetAssignmentsByUser(int taskasid)
    {
         var taskas = context.TaskAssignments.Where(x=>x.UserId==taskasid).ToListAsync();
         return new Response<List<TaskAssignment>>(HttpStatusCode.OK,"ok", await taskas);
    }

    public async Task<Response<List<TaskAssignment>>> GetAsync()
    {
    return new Response<List<TaskAssignment>>(HttpStatusCode.OK,"ok",await context.TaskAssignments.ToListAsync());

    }

    public async Task<Response<string>> UpdateAsync(int taskasid, UpdateTaskAssignmentDto taskasDto)
    {
          var res = await context.TaskAssignments.FindAsync(taskasid);
          res.TaskId=taskasDto.TaskId;
          res.UserId=taskasDto.UserId;
        await context.SaveChangesAsync();
        return new Response<string>(HttpStatusCode.OK,"ok");
    }
}
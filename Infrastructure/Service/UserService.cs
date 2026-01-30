using System.Security.Cryptography.X509Certificates;
using System.Net;
using Microsoft.EntityFrameworkCore;
public class UserService(ApplicationDbcontext dbcontext) : IUserService
{
    private readonly ApplicationDbcontext context = dbcontext;

    public async Task<Response<string>> AddAsync(AddUserDto userDto)
    {
       var user = new User
       {
           Name=userDto.Name,
           Email=userDto.Email
       };
       await context.AddAsync(user);
       await context.SaveChangesAsync();
      return  new Response<string>(HttpStatusCode.OK,"Ok");
    }

    public async Task<Response<string>> DeleteAsync(int userid)
    {
        var res = await context.Users.FindAsync(userid);
         context.Users.Remove(res);
         await context.SaveChangesAsync();
        return new Response<string>(HttpStatusCode.OK,"ok");
    }

    public async Task<Response<List<User>>> GetAsync()
    {
        return new Response<List<User>>(HttpStatusCode.OK,"ok",await context.Users.ToListAsync());
    }

    public async Task<Response<User>> GetUsersWithMostTasks(int userid)
    {
            var res = await context.Users.Join(context.Tassks,
             u => u.Id,                      
            t => t.UserId,                 
            (u, t) => new { Users = u, t.Id })
           .GroupBy(x => x.Users)              
           .Select(g => new 
        { 
            User = g.Key, 
            TaskCount = g.Count() 
        })
        .OrderByDescending(x => x.TaskCount)
        .FirstOrDefaultAsync();  
        return new Response<User>(HttpStatusCode.OK,"ok",res.User);
    }

    public async Task<Response<string>> UpdateAsync(int userid,UpdateUserDto userDto)
    {
        var res = await context.Users.FindAsync(userid);
         res.Name=userDto.Name;
         res.Email=userDto.Email;
             await context.SaveChangesAsync();
        return new Response<string>(HttpStatusCode.OK,"ok");
    }
}
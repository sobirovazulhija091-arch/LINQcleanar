using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class UserController(IUserService userService):ControllerBase
{
     [HttpPost]
      public async Task<Response<string>> AddAsync(AddUserDto userDto)
    {
        return await userService.AddAsync(userDto);
    }
    [HttpDelete]
      public async Task<Response<string>>  DeleteAsync(int userid)
    {
        return await userService.DeleteAsync(userid);
    }
    [HttpPut]
      public async Task<Response<string>> UpdateAsync(int userid,UpdateUserDto userDto)
    {
        return await userService.UpdateAsync(userid,userDto);
    }
    [HttpGet("userid")]
      public async Task<Response<User>>  GetUsersWithMostTasks(int userid)
    {
        return await userService.GetUsersWithMostTasks(userid);
    }
     [HttpGet]
      public async Task<Response<List<User>>> GetAsync()
    {
        return await userService.GetAsync();
    }
}
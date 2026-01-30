public interface IProjectService
{
     Task<Response<string>> AddAsync(AddProjectDto projectDto);
     Task<Response<string>>  DeleteAsync(int projectid);
     Task<Response<string>> UpdateAsync(int projectid,UpdateProjectDto projectDto);
     // Task<Response<Project>>  GetProjectsWithMostTasks(int projectid);
     Task<Response<List<Project>>>  GetAsync();
}
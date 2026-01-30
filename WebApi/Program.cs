using Microsoft.EntityFrameworkCore;
var builder = WebApplication.CreateBuilder(args);
builder.Services.AddScoped<IProjectService, ProjectService>();
builder.Services.AddScoped<ITaskService,TaskService>();
builder.Services.AddScoped<ITaskAssignmentService , TaskAssignmentService>();
builder.Services.AddScoped<IUserService , UserService>();
builder.Services.AddOpenApi();
builder.Services.AddControllers();
builder.Services.AddLogging(conf=>{conf.AddConsole();});
builder.Services.AddDbContext<ApplicationDbcontext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection"))
);
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwaggerUI();
    app.UseSwagger();
}

 app.MapOpenApi();
 app.UseMiddleware<RequestTimeMiddleware>();
 app.MapControllers();
app.Run();

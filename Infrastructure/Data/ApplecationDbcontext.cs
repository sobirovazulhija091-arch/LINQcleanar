using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
public class ApplicationDbcontext(DbContextOptions<ApplicationDbcontext> options) : DbContext(options)
{
    public DbSet<Tassk> Tassks{get;set;}
    public DbSet<Project> Projects {get;set;}
    public DbSet<User> Users{get;set;}
    public DbSet<TaskAssignment> TaskAssignments{get;set;}
    protected override void OnModelCreating(ModelBuilder model) 
    {
        base.OnModelCreating(model);
         model.Entity<Tassk>(builder =>
        {
            builder.HasOne<User>()
                .WithMany()
                .HasForeignKey(x => x.UserId);

            builder.HasOne<Project>()
                .WithMany()
                .HasForeignKey(x => x.ProjectId);
        });
        model.Entity<TaskAssignment>(builder=>
        {
             builder.HasOne<Tassk>()
        .WithMany()
        .HasForeignKey(x=>x.TaskId);
        
          builder.HasOne<User>()
                .WithMany()
                .HasForeignKey(x => x.UserId);
        }
        );
        
    }
    }
public class ApplicationDbContextFactory
    : IDesignTimeDbContextFactory<ApplicationDbcontext>
{
    public ApplicationDbcontext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<ApplicationDbcontext>();

        optionsBuilder.UseNpgsql(
            "Host=localhost;Port=5432;Database=linqclean;Username=postgres;Password=1234"
        );

        return new ApplicationDbcontext(optionsBuilder.Options);
    }
}

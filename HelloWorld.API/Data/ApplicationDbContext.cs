using Microsoft.EntityFrameworkCore;

namespace HelloWorld.API; // Make sure this matches your project name

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Job> Jobs { get; set; }
}
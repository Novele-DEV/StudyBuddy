using System.Security.Cryptography.X509Certificates;
using StudyBuddy.Entities;
using Microsoft.EntityFrameworkCore.sqlite;
using Microsoft.Extensions.Options;
using Microsoft.Net.Http.Headers;
using Microsoft.EntityFrameWorkCore.Design;

using System.Dynamic;
using System.Windows.Markup;
namespace StudyBuddy.Infrastructure.Database;

public class DatabaseContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbsSet<Assessment> Assessments => Set<Assessment>();
    public DbSet<InternalTest> InternalTests => Set<InternalTest>();

    public DbSet<Module> Modules => Set<Module>();

    public DbSet<Resource> Resources => Set<Resource>();

    public Dbset<StudySession> StudySessions => Set<StudySession>();

    public Dbset<Student> Students => Set<Student>();
    public DbSet<Topic> Topics => Set<Topic>();
    public DbSet<WorkDay> WorkDays => Set<WorkDay>();
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        

    }
}

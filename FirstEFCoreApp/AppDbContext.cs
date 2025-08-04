using Microsoft.EntityFrameworkCore;

namespace FirstEFCoreApp;

public class AppDbContext : DbContext
{
    
    private const string ConnectionString = "Server=localhost,1433;Initial Catalog=EFCoreExamples;User ID=sa;Password=dbAdminH3SL0;TrustServerCertificate=true;";

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlServer(ConnectionString);
    }
    
    public DbSet<Book> Books { get; set; }
}
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using million_property_domain.Entities;
using million_property_infrastructure.Configurations;
using million_property_infrastructure.Models;

namespace million_property_infrastructure.Contexts;

public class MillionContext : DbContext
{
    private IConfiguration configuration { get; set; }
    public MillionContext()
    {
        configuration = AppSettings.GetConfiguration();
    }

    public MillionContext(DbContextOptions<MillionContext> options) : base(options)
    {
        configuration = AppSettings.GetConfiguration();
    }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        var conn = configuration.GetSection("Database")["ConnectionString"] ?? configuration.GetConnectionString("Default");
        Console.WriteLine("Connection String: " + conn);
        if (!string.IsNullOrWhiteSpace(conn))
        {
            optionsBuilder.UseSqlServer(conn,
            sqlOptions =>
                {
                // Configura el comportamiento de reintento en caso de fallos transitorios
                sqlOptions.EnableRetryOnFailure(
                        maxRetryCount: 2, // Maximum number of retries
                        maxRetryDelay: TimeSpan.FromSeconds(30), // Maximum delay between retries
                        errorNumbersToAdd: null // Optional: Add specific SQL error numbers to retry on
                    );
                });
        }
    }


    public DbSet<Owner> Owners => Set<Owner>();
    public DbSet<Property> Properties => Set<Property>();
    public DbSet<PropertyImage> PropertyImages => Set<PropertyImage>();
    public DbSet<PropertyTrace> PropertyTraces => Set<PropertyTrace>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Aplica todas las configuraciones IEntityTypeConfiguration del ensamblado
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(MillionContext).Assembly);

        modelBuilder.ApplyConfiguration(new OwnerModel());
        modelBuilder.ApplyConfiguration(new PropertyModel());
        modelBuilder.ApplyConfiguration(new PropertyImageModel());
        modelBuilder.ApplyConfiguration(new PropertyTraceConfig());
    }
}

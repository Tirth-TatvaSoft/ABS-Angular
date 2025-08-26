using AppointmentBookingSystemCore.Models;
using Microsoft.EntityFrameworkCore;

namespace AppointmentBookingSystemRepository;

public class AppointmentBookingSystemDbContext : DbContext
{
    public AppointmentBookingSystemDbContext(DbContextOptions<AppointmentBookingSystemDbContext> options)
        : base(options)
    {
    }
    public DbSet<Users> Users { get; set; }
    public DbSet<RefreshToken> RefreshTokens { get; set; }
    public DbSet<Appointments> Appointments { get; set; }
    public DbSet<Feedback> Feedbacks { get; set; }
    public DbSet<ProviderAvailability> ProviderAvailabilities { get; set; }
    public DbSet<ProviderServiceMapping> ProviderServiceMappings { get; set; }
    public DbSet<WorkingDayMapping> WorkingDayMappings { get; set; }
    public DbSet<Service> Services { get; set; }
    public DbSet<ProviderBreak> ProviderBreaks { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
    }
}

using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using SachinCoat.Domain.Entities;

//using SachinCoat.Domain.Entities;
using SachinCoat.Infrastructure.Identity;

namespace SachinCoat.Infrastructure.Persistence.Seeder;

public class SachinCoatDbContext : IdentityDbContext<AppUser>
{
    public SachinCoatDbContext(DbContextOptions<SachinCoatDbContext> options) : base(options)
    {
    }
    public DbSet<City> Cities { get; set; }

    public DbSet<Area> Areas { get; set; }

    public DbSet<Pincode> Pincodes { get; set; }

    public DbSet<Location> Locations { get; set; }
    public DbSet<BusinessProfile> BusinessProfiles { get; set; }
    public DbSet<MediaFile> MediaFiles { get; set; }
    public DbSet<BusinessMedia> BusinessMedia { get; set; }
    public DbSet<Client> Clients { get; set; }
    public DbSet<Contact> Contacts { get; set; }
    public DbSet<Service> Services { get; set; }
    public DbSet<Enquiry> Enquiries { get; set; }
    public DbSet<Project> Projects { get; set; }
    public DbSet<ProjectMedia> ProjectMedia { get; set; }
    public DbSet<Testimonial> Testimonials { get; set; }
    public DbSet<Worker> Workers { get; set; }
    public DbSet<WorkerAssignment> WorkerAssignments { get; set; }
    public DbSet<WorkerLocationLog> WorkerLocationLogs { get; set; }
    public DbSet<WorkerServiceArea> WorkerServiceAreas { get; set; }
}
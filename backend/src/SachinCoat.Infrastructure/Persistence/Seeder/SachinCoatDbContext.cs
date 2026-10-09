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


}
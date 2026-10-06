using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using SachinCoat.Infrastructure.Identity;

namespace SachinCoat.Infrastructure.Persistence.Seeder
{
    public class SachinCoatDbContext : IdentityDbContext<AppUser>
    {
        public SachinCoatDbContext(
            DbContextOptions<SachinCoatDbContext> options) : base(options)
        {
        }
    }
}
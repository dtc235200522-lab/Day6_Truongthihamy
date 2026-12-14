using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Day6_Truongthihamy.Data
{
    public class Day6_TruongthihamyContext(DbContextOptions<Day6_TruongthihamyContext> options)
        : IdentityDbContext<IdentityUser, IdentityRole, string>(options)
    {
        public DbSet<Day6_Truongthihamy.Models.Product> Product { get; set; } = default!;

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);
        }
    }
}
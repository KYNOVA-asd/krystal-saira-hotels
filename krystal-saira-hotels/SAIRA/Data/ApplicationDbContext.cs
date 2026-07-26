using Microsoft.EntityFrameworkCore;
using SAIRA.Data.Entities;

namespace SAIRA.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options) {}

        public DbSet<Usuario> Usuarios { get; set; }
        // Luego agregas más DbSet
    }
}

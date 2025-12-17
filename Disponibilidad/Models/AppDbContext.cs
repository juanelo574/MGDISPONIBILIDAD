using Microsoft.EntityFrameworkCore;

namespace Disponibilidad.Models
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options ) : base(options)
        {

        }
       public DbSet<Tractor> Tractores { get; set; }
       public DbSet<Implemento> Implementos { get; set; }

        public void OnmodelbuilderCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Tractor>()
                .HasMany(t => t.Implementos)
                .WithOne(i => i.Tractor)
                .HasForeignKey(i => i.TractorId);
                
        }
    }
}

using Microsoft.EntityFrameworkCore;
using VetCareAG.Models;

namespace VetCareAG.Data
{
    public class VetCareDbContext : DbContext
    {
        public VetCareDbContext(
            DbContextOptions<VetCareDbContext> options)
            : base(options)
        {
        }

        public DbSet<Proprietaire> Proprietaires { get; set; }
        public DbSet<Veterinaire> Veterinaires { get; set; }
        public DbSet<Animal> Animaux { get; set; }
        public DbSet<Consultation> Consultations { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Consultation>()
                .HasOne(c => c.Veterinaire)
                .WithMany(v => v.Consultations)
                .HasForeignKey(c => c.VeterinaireId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
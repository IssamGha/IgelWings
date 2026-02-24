using Microsoft.EntityFrameworkCore;
namespace IgelWings.Models
{
   

    public class IgelWingsDbContext : DbContext
    {
        public IgelWingsDbContext(DbContextOptions<IgelWingsDbContext> options)
            : base(options)
        {
        }

        public DbSet<Kunde> Kunden { get; set; }
        public DbSet<Fracht> Frachten { get; set; }
        public DbSet<Pilot> Piloten { get; set; }
        public DbSet<Flugzeug> Flugzeuge { get; set; }
        public DbSet<Flug> Fluege { get; set; }
        public DbSet<FrachtFlug> FrachtFluege { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Composite Key für m:n
            modelBuilder.Entity<FrachtFlug>()
                .HasKey(ff => new { ff.FrachtID, ff.FlugID });

            // Beziehung Kapitän
            modelBuilder.Entity<Flug>()
                .HasOne(f => f.Kapitaen)
                .WithMany(p => p.FluegeAlsKapitaen)
                .HasForeignKey(f => f.KapitaenID)
                .OnDelete(DeleteBehavior.Restrict);

            // Beziehung CoPilot
            modelBuilder.Entity<Flug>()
                .HasOne(f => f.CoPilot)
                .WithMany(p => p.FluegeAlsCoPilot)
                .HasForeignKey(f => f.CoPilotID)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}

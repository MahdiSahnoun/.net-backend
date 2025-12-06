using E_sante.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace E_sante.Context
{
    public class AppDbContext : IdentityDbContext<ApplicationUser>
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        // DbSets pour tes entités métier
        public DbSet<Patient> Patients { get; set; }
        public DbSet<Pharmacien> Pharmaciens { get; set; }
        public DbSet<Medicament> Medicaments { get; set; }
        public DbSet<Ordonnance> Ordonnances { get; set; }
        public DbSet<OrdonnanceMedicament> OrdonnanceMedicaments { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder); // IMPORTANT: garde Identity tables

            // Configuration des relations
            builder.Entity<Ordonnance>()
                .HasOne(o => o.Patient)
                .WithMany(p => p.Ordonnances)
                .HasForeignKey(o => o.PatientId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<Ordonnance>()
                .HasOne(o => o.Pharmacien)
                .WithMany(ph => ph.Ordonnances)
                .HasForeignKey(o => o.PharmacienId)
                .OnDelete(DeleteBehavior.Cascade);


            builder.Entity<OrdonnanceMedicament>()
                .HasKey(om => new { om.OrdonnanceId, om.MedicamentId });

            builder.Entity<OrdonnanceMedicament>()
                .HasOne(om => om.Ordonnance)
                .WithMany(o => o.OrdonnanceMedicaments)
                .HasForeignKey(om => om.OrdonnanceId)
                .OnDelete(DeleteBehavior.Cascade);   // ✅ si tu veux cascade explicite


            builder.Entity<OrdonnanceMedicament>()
                .HasOne(om => om.Medicament)
                .WithMany(m => m.OrdonnanceMedicaments)
                .HasForeignKey(om => om.MedicamentId);

            builder.Entity<Patient>()
                .HasOne(p => p.Pharmacien)
                .WithMany(ph => ph.Patients)
                .HasForeignKey(p => p.PharmacienId)
                .OnDelete(DeleteBehavior.Restrict);   // ou Cascade selon ce que tu veux

        }
    }
}

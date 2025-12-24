using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using OdevDagitimPortali.Models;

namespace OdevDagitimPortali.Data
{
    public class ApplicationDbContext : IdentityDbContext<Kullanici>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Odev> Odevler { get; set; }
        public DbSet<ProjeKonusu> ProjeKonulari { get; set; }
        public DbSet<Sube> Subeler { get; set; }  // YENİ

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // Odev - Kullanici ilişkisi
            builder.Entity<Odev>()
                .HasOne(o => o.Kullanici)
                .WithMany(k => k.Odevler)
                .HasForeignKey(o => o.KullaniciId)
                .OnDelete(DeleteBehavior.SetNull);

            // Odev - Sube ilişkisi - YENİ
            builder.Entity<Odev>()
                .HasOne(o => o.Sube)
                .WithMany(s => s.Odevler)
                .HasForeignKey(o => o.SubeId)
                .OnDelete(DeleteBehavior.SetNull);

            // Kullanici - Sube ilişkisi - YENİ
            builder.Entity<Kullanici>()
                .HasOne(k => k.Sube)
                .WithMany(s => s.Ogrenciler)
                .HasForeignKey(k => k.SubeId)
                .OnDelete(DeleteBehavior.SetNull);

            // Index'ler
            builder.Entity<Kullanici>()
                .HasIndex(k => k.OgrenciNo)
                .IsUnique();

            builder.Entity<ProjeKonusu>()
                .HasIndex(p => p.AtananOgrenciNo);
        }
    }
}
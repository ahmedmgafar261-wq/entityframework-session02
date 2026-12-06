using EventHubApp.Configurations;
using EventHubApp.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;


namespace EventHubApp.DbContexts
{
    internal class EventHubDbContext : DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(
                "Server=localhost\\SQL2022;Database=EventHubDb;Trusted_Connection=True;TrustServerCertificate=True"
            );
        }

        public DbSet<Organizer> Organizers { get; set; }
        public DbSet<OrganizerProfile> OrganizerProfiles { get; set; }
        public DbSet<Event> Events { get; set; }
        public DbSet<Attendee> Attendees { get; set; }
        public DbSet<Badge> Badges { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // الطريقة الأولى: كلاس إعداد منفصل
            modelBuilder.ApplyConfiguration(new EventConfiguration());

            // الطريقة الثانية: مباشرة داخل OnModelCreating
            modelBuilder.Entity<OrganizerProfile>(entity =>
            {
                entity.ToTable("OrganizerProfiles");
                entity.HasKey(p => p.Id);

                entity.Property(p => p.Bio).HasMaxLength(500);
                entity.Property(p => p.WebsiteUrl).HasMaxLength(250);
                entity.Property(p => p.LogoUrl).HasMaxLength(300);

                entity.HasOne(p => p.Organizer)
                    .WithOne(o => o.Profile)
                    .HasForeignKey<OrganizerProfile>(p => p.OrganizerId)
                    .IsRequired()
                    .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<Badge>(entity =>
            {
                entity.ToTable("Badges");
                entity.HasKey(b => b.Id);

                entity.Property(b => b.BadgeNumber)
                    .IsRequired()
                    .HasMaxLength(50);

                entity.HasIndex(b => new { b.AttendeeId, b.BadgeNumber })
                    .IsUnique();

                entity.Property(b => b.IssuedDate)
                    .IsRequired();

                entity.Property(b => b.Tier)
                    .IsRequired();

                entity.HasOne(b => b.Attendee)
                    .WithOne(a => a.Badge)
                    .HasForeignKey<Badge>(b => b.AttendeeId)
                    .IsRequired()
                    .OnDelete(DeleteBehavior.Cascade);
            });
        }
    }
}

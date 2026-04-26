using EF_Core_Assigment_02.Data.Configurations;
using EF_Core_Assigment_02.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace EF_Core_Assigment_02.Data
{
    internal class AppDbContext:DbContext
    {
        public DbSet<Organizer> Organizers { get; set; }
        public DbSet<OrganizerProfile> Profiles { get; set; }
        public DbSet<Event> Events { get; set; }
        public DbSet<Attendee> Attendees { get; set; }
        public DbSet<Badge> Badges { get; set; }
        public DbSet<Registration> Registrations { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder options)
        {
            options.UseSqlServer("Server=.;Database=EventHubDb;Trusted_Connection=True;");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Event>(entity =>
            {
                entity.Property(e => e.Title).IsRequired().HasMaxLength(200);

                entity.HasOne(e => e.Organizer)
                      .WithMany(o => o.Events)
                      .HasForeignKey(e => e.OrganizerId);

                entity.HasOne(e => e.ParentEvent)
                      .WithMany(e => e.Sessions)
                      .HasForeignKey(e => e.ParentEventId)
                      .OnDelete(DeleteBehavior.Restrict);
                entity.Property<DateTime>("CreatedAt");
                entity.Property<DateTime>("LastModified");
            });

            modelBuilder.Entity<Badge>(entity =>
            {
                entity.HasOne(b => b.Attendee)
                      .WithOne(a => a.Badge)
                      .HasForeignKey<Badge>(b => b.AttendeeId);

                entity.Property(b => b.BadgeNumber)
                      .IsRequired();
            });

            modelBuilder.ApplyConfiguration(new AttendeeConfig());
            modelBuilder.ApplyConfiguration(new RegistrationConfig());
        }
    }
}

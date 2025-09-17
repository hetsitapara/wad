using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using UniVolunteer.Web.Models;

namespace UniVolunteer.Web.Data
{
    // Application DbContext combining Identity and domain entities
    public class ApplicationDbContext : IdentityDbContext<IdentityUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        public DbSet<Ngo> Ngos => Set<Ngo>();
        public DbSet<Event> Events => Set<Event>();
        public DbSet<VolunteerProfile> VolunteerProfiles => Set<VolunteerProfile>();
        public DbSet<EventRegistration> EventRegistrations => Set<EventRegistration>();
        public DbSet<Attendance> Attendances => Set<Attendance>();
        public DbSet<Feedback> Feedbacks => Set<Feedback>();

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // NGO Admin relationship
            builder.Entity<Ngo>()
                .HasOne(n => n.AdminUser)
                .WithMany()
                .HasForeignKey(n => n.AdminUserId)
                .OnDelete(DeleteBehavior.Restrict);

            // Event relationships
            builder.Entity<Event>()
                .HasOne(e => e.Ngo)
                .WithMany(n => n.Events)
                .HasForeignKey(e => e.NgoId)
                .OnDelete(DeleteBehavior.Cascade);

            // VolunteerProfile to IdentityUser
            builder.Entity<VolunteerProfile>()
                .HasOne(v => v.User)
                .WithMany()
                .HasForeignKey(v => v.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            // Unique registration per event+volunteer
            builder.Entity<EventRegistration>()
                .HasIndex(r => new { r.EventId, r.VolunteerProfileId })
                .IsUnique();

            // Attendance unique per event+volunteer
            builder.Entity<Attendance>()
                .HasIndex(a => new { a.EventId, a.VolunteerProfileId })
                .IsUnique();
        }
    }
}



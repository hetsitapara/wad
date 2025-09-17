


using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace UniVolunteer.Web.Models
{
    // Core entities for NGOs, Events, Volunteers, Registrations, Attendance, and Feedback

    public class Ngo
    {
        public int Id { get; set; }

        [Required, StringLength(200)]
        public string Name { get; set; } = string.Empty;

        [StringLength(500)]
        public string? Description { get; set; }

        [StringLength(200)]
        public string? Address { get; set; }

        [StringLength(100)]
        public string? ContactPerson { get; set; }

        [EmailAddress, StringLength(200)]
        public string? ContactEmail { get; set; }

        [Phone, StringLength(30)]
        public string? ContactPhone { get; set; }

        // Foreign key to the Identity user who is the NGO Admin
        [Required]
        public string AdminUserId { get; set; } = string.Empty;

        public IdentityUser? AdminUser { get; set; }

        public List<Event> Events { get; set; } = new List<Event>();
    }

    public class Event
    {
        public int Id { get; set; }

        [Required, StringLength(200)]
        public string Title { get; set; } = string.Empty;

        [StringLength(1000)]
        public string? Description { get; set; }

        [Required]
        public DateTime StartDate { get; set; }

        [Required]
        public DateTime EndDate { get; set; }

        [Required]
        public int Capacity { get; set; }

        [StringLength(200)]
        public string? Location { get; set; }

        [StringLength(200)]
        public string? Cause { get; set; }

        [StringLength(200)]
        public string? SkillsRequired { get; set; }

        [Required]
        public int NgoId { get; set; }

        public Ngo? Ngo { get; set; }

        public List<EventRegistration> Registrations { get; set; } = new List<EventRegistration>();

        public List<Attendance> Attendances { get; set; } = new List<Attendance>();
    }

    public class VolunteerProfile
    {
        public int Id { get; set; }

        [Required]
        public string UserId { get; set; } = string.Empty;
        public IdentityUser? User { get; set; }

        [StringLength(200)]
        public string? FullName { get; set; }

        [StringLength(200)]
        public string? Interests { get; set; }

        public List<EventRegistration> Registrations { get; set; } = new List<EventRegistration>();
    }

    public enum RegistrationStatus
    {
        Pending = 0,
        Confirmed = 1,
        Waitlisted = 2,
        Cancelled = 3
    }

    public class EventRegistration
    {
        public int Id { get; set; }

        [Required]
        public int EventId { get; set; }
        public Event? Event { get; set; }

        [Required]
        public int VolunteerProfileId { get; set; }
        public VolunteerProfile? VolunteerProfile { get; set; }

        [Required]
        public RegistrationStatus Status { get; set; } = RegistrationStatus.Pending;

        public DateTime RegisteredAt { get; set; } = DateTime.UtcNow;
    }

    public class Attendance
    {
        public int Id { get; set; }

        [Required]
        public int EventId { get; set; }
        public Event? Event { get; set; }

        [Required]
        public int VolunteerProfileId { get; set; }
        public VolunteerProfile? VolunteerProfile { get; set; }

        public DateTime? CheckInTime { get; set; }
        public DateTime? CheckOutTime { get; set; }

        public double HoursAttended { get; set; }
    }

    public class Feedback
    {
        public int Id { get; set; }

        [Required]
        public int EventId { get; set; }
        public Event? Event { get; set; }

        [Required]
        public int VolunteerProfileId { get; set; }
        public VolunteerProfile? VolunteerProfile { get; set; }

        [Required, StringLength(1000)]
        public string Comments { get; set; } = string.Empty;

        [Range(1, 5)]
        public int Rating { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}



using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ScissorCombApp.Models
{
    [Table("Users")]
    public class User
    {
        [Key]
        [Column("user_id")]
        public int UserId { get; set; }

        [Column("identity_user_id")]
        [StringLength(450)]
        public string? IdentityUserId { get; set; }

        [Column("first_name")]
        [StringLength(50)]
        [Required(ErrorMessage = "First name is required.")]
        public string FirstName { get; set; } = string.Empty;

        [Column("middle_name")]
        [StringLength(50)]
        public string? MiddleName { get; set; }

        [Column("last_name")]
        [StringLength(50)]
        [Required(ErrorMessage = "Last name is required.")]
        public string LastName { get; set; } = string.Empty;

        [Column("contact_num")]
        [StringLength(20)]
        [Required(ErrorMessage = "Contact number is required.")]
        public string ContactNum { get; set; } = string.Empty;

        [Column("email")]
        [StringLength(100)]
        [Required(ErrorMessage = "Email is required.")]
        [EmailAddress(ErrorMessage = "Invalid email address.")]
        public string Email { get; set; } = string.Empty;

        [Column("birth_date")]
        [DataType(DataType.Date)]
        public DateTime? BirthDate { get; set; }

        [Column("status")]
        [StringLength(20)]
        public string Status { get; set; } = "Active"; // Active/Inactive/Banned

        [Column("loyalty_points")]
        public int LoyaltyPoints { get; set; } = 0;

        [Column("last_visit")]
        public DateTime? LastVisit { get; set; }

        [Column("created_at")]
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        [Column("preferred_notification")]
        [StringLength(20)]
        public string PreferredNotification { get; set; } = "SMS"; // Email/SMS/Both

        [Column("tags")]
        public string? Tags { get; set; } // JSON array

        [Column("style_formula")]
        public string? StyleFormula { get; set; }

        [Column("preference_notes")]
        public string? PreferenceNotes { get; set; }

        [Column("is_deleted")]
        public bool IsDeleted { get; set; } = false;

        // Navigation properties
        public virtual CustomerLoyalty? CustomerLoyalty { get; set; }
        public virtual ICollection<Employee> Employees { get; set; } = new List<Employee>();
        public virtual ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();
        public virtual ICollection<CustomerInteraction> CustomerInteractions { get; set; } = new List<CustomerInteraction>();
        public virtual ICollection<SupportTicket> SupportTickets { get; set; } = new List<SupportTicket>();
        public virtual ICollection<Notification> Notifications { get; set; } = new List<Notification>();
        public virtual ICollection<CustomerFeedback> Feedbacks { get; set; } = new List<CustomerFeedback>();

        [NotMapped]
        public string FullName => $"{FirstName} {(string.IsNullOrEmpty(MiddleName) ? "" : MiddleName + " ")}{LastName}";
    }
}

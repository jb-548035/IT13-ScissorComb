using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ScissorCombApp.Models
{
    [Table("CustomerFeedback")]
    public class CustomerFeedback
    {
        [Key]
        [Column("feedback_id")]
        public int FeedbackId { get; set; }

        [Column("appointment_id")]
        [Required]
        public int AppointmentId { get; set; }

        [Column("user_id")]
        [Required]
        public int UserId { get; set; }

        [Column("rating")]
        [Range(1, 5, ErrorMessage = "Rating must be between 1 and 5.")]
        [Required(ErrorMessage = "Rating is required.")]
        public int Rating { get; set; }

        [Column("comments")]
        public string? Comments { get; set; }

        [Column("category")]
        [StringLength(30)]
        [Required(ErrorMessage = "Category is required.")]
        public string Category { get; set; } = "Service"; // Service/Cleanliness/WaitTime/Staff/Ambiance

        [Column("date_submitted")]
        public DateTime DateSubmitted { get; set; } = DateTime.Now;

        [Column("is_public")]
        public bool IsPublic { get; set; } = false;

        // Navigation properties
        [ForeignKey("AppointmentId")]
        public virtual Appointment Appointment { get; set; } = null!;

        [ForeignKey("UserId")]
        public virtual User User { get; set; } = null!;
    }
}

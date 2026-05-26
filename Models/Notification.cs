using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ScissorCombApp.Models
{
    [Table("Notifications")]
    public class Notification
    {
        [Key]
        [Column("notification_id")]
        public int NotificationId { get; set; }

        [Column("user_id")]
        [Required]
        public int UserId { get; set; }

        [Column("message")]
        [StringLength(500)]
        [Required(ErrorMessage = "Message is required.")]
        public string Message { get; set; } = string.Empty;

        [Column("type")]
        [StringLength(30)]
        [Required]
        public string Type { get; set; } = "Reminder"; // Appointment/Birthday/Promo/Loyalty/Reminder

        [Column("channel")]
        [StringLength(20)]
        [Required]
        public string Channel { get; set; } = "SMS"; // Email/SMS/InApp

        [Column("status")]
        [StringLength(20)]
        public string Status { get; set; } = "Pending"; // Pending/Sent/Failed/Read

        [Column("scheduled_for")]
        public DateTime? ScheduledFor { get; set; }

        [Column("sent_at")]
        public DateTime? SentAt { get; set; }

        [Column("read_at")]
        public DateTime? ReadAt { get; set; }

        // Navigation properties
        [ForeignKey("UserId")]
        public virtual User User { get; set; } = null!;
    }
}

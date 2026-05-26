using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ScissorCombApp.Models
{
    [Table("Appointments")]
    public class Appointment
    {
        [Key]
        [Column("appointment_id")]
        public int AppointmentId { get; set; }

        [Column("user_id")]
        [Required]
        public int UserId { get; set; }

        [Column("employee_id")]
        [Required]
        public int EmployeeId { get; set; }

        [Column("appointment_datetime")]
        [Required(ErrorMessage = "Appointment date and time is required.")]
        public DateTime AppointmentDatetime { get; set; }

        [Column("duration_minutes")]
        [Required]
        public int DurationMinutes { get; set; }

        [Column("status")]
        [StringLength(20)]
        public string Status { get; set; } = "Pending"; // Pending/Confirmed/Completed/Cancelled/NoShow

        [Column("total_price", TypeName = "decimal(10, 2)")]
        public decimal TotalPrice { get; set; }

        [Column("cancellation_reason")]
        [StringLength(500)]
        public string? CancellationReason { get; set; }

        [Column("created_at")]
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        [Column("reminder_sent_at")]
        public DateTime? ReminderSentAt { get; set; }

        [Column("is_deleted")]
        public bool IsDeleted { get; set; } = false;

        // Navigation properties
        [ForeignKey("UserId")]
        public virtual User User { get; set; } = null!;

        [ForeignKey("EmployeeId")]
        public virtual Employee Employee { get; set; } = null!;

        public virtual ICollection<AppointmentService> AppointmentServices { get; set; } = new List<AppointmentService>();
        public virtual ICollection<CustomerFeedback> Feedbacks { get; set; } = new List<CustomerFeedback>();
    }
}

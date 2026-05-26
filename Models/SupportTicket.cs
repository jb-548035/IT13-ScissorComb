using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ScissorCombApp.Models
{
    [Table("SupportTickets")]
    public class SupportTicket
    {
        [Key]
        [Column("ticket_id")]
        public int TicketId { get; set; }

        [Column("user_id")]
        [Required]
        public int UserId { get; set; }

        [Column("ticket_type")]
        [StringLength(20)]
        [Required(ErrorMessage = "Ticket type is required.")]
        public string TicketType { get; set; } = "Inquiry"; // Complaint/Inquiry/Request/Feedback

        [Column("priority")]
        [StringLength(20)]
        public string Priority { get; set; } = "Medium"; // Low/Medium/High/Urgent

        [Column("status")]
        [StringLength(20)]
        public string Status { get; set; } = "Open"; // Open/InProgress/Resolved/Closed

        [Column("subject")]
        [StringLength(200)]
        [Required(ErrorMessage = "Subject is required.")]
        public string Subject { get; set; } = string.Empty;

        [Column("description")]
        [Required(ErrorMessage = "Description is required.")]
        public string Description { get; set; } = string.Empty;

        [Column("resolution_notes")]
        public string? ResolutionNotes { get; set; }

        [Column("assigned_to_employee_id")]
        public int? AssignedToEmployeeId { get; set; }

        [Column("created_at")]
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        [Column("resolved_at")]
        public DateTime? ResolvedAt { get; set; }

        // Navigation properties
        [ForeignKey("UserId")]
        public virtual User User { get; set; } = null!;

        [ForeignKey("AssignedToEmployeeId")]
        public virtual Employee? AssignedToEmployee { get; set; }
    }
}

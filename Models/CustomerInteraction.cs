using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ScissorCombApp.Models
{
    [Table("CustomerInteractions")]
    public class CustomerInteraction
    {
        [Key]
        [Column("interaction_id")]
        public int InteractionId { get; set; }

        [Column("user_id")]
        [Required]
        public int UserId { get; set; }

        [Column("interaction_type")]
        [StringLength(20)]
        [Required(ErrorMessage = "Interaction type is required.")]
        public string InteractionType { get; set; } = "InPerson"; // Email/Call/SMS/InPerson/Chat

        [Column("subject")]
        [StringLength(200)]
        [Required(ErrorMessage = "Subject is required.")]
        public string Subject { get; set; } = string.Empty;

        [Column("notes")]
        public string? Notes { get; set; }

        [Column("agent_employee_id")]
        public int? AgentEmployeeId { get; set; }

        [Column("interaction_date")]
        public DateTime InteractionDate { get; set; } = DateTime.Now;

        // Navigation properties
        [ForeignKey("UserId")]
        public virtual User User { get; set; } = null!;

        [ForeignKey("AgentEmployeeId")]
        public virtual Employee? AgentEmployee { get; set; }
    }
}

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ScissorCombApp.Models
{
    [Table("AppointmentServices")]
    public class AppointmentService
    {
        [Key]
        [Column("app_service_id")]
        public int AppServiceId { get; set; }

        [Column("appointment_id")]
        [Required]
        public int AppointmentId { get; set; }

        [Column("service_id")]
        [Required]
        public int ServiceId { get; set; }

        [Column("price_at_booking", TypeName = "decimal(10, 2)")]
        [Required]
        public decimal PriceAtBooking { get; set; }

        [Column("remarks")]
        [StringLength(500)]
        public string? Remarks { get; set; }

        // Navigation properties
        [ForeignKey("AppointmentId")]
        public virtual Appointment Appointment { get; set; } = null!;

        [ForeignKey("ServiceId")]
        public virtual Service Service { get; set; } = null!;
    }
}

using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ScissorCombApp.Models
{
    [Table("Services")]
    public class Service
    {
        [Key]
        [Column("service_id")]
        public int ServiceId { get; set; }

        [Column("service_name")]
        [StringLength(100)]
        [Required(ErrorMessage = "Service name is required.")]
        public string ServiceName { get; set; } = string.Empty;

        [Column("base_price", TypeName = "decimal(10, 2)")]
        [Range(0, 100000, ErrorMessage = "Price must be non-negative.")]
        [Required(ErrorMessage = "Base price is required.")]
        public decimal BasePrice { get; set; }

        [Column("default_duration_minutes")]
        [Range(1, 1440, ErrorMessage = "Duration must be greater than 0 minutes.")]
        [Required(ErrorMessage = "Default duration is required.")]
        public int DefaultDurationMinutes { get; set; }

        [Column("category")]
        [StringLength(50)]
        [Required(ErrorMessage = "Category is required.")]
        public string Category { get; set; } = "Haircut"; // Haircut/Shave/Coloring/Treatment

        [Column("is_active")]
        public bool IsActive { get; set; } = true;

        [Column("is_deleted")]
        public bool IsDeleted { get; set; } = false;

        // Navigation properties
        public virtual ICollection<AppointmentService> AppointmentServices { get; set; } = new List<AppointmentService>();
    }
}

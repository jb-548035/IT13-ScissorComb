using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ScissorCombApp.Models
{
    [Table("Reports")]
    public class Report
    {
        [Key]
        [Column("report_id")]
        public int ReportId { get; set; }

        [Column("generated_by_admin_id")]
        [Required]
        public int GeneratedByAdminId { get; set; }

        [Column("report_type")]
        [StringLength(50)]
        [Required]
        public string ReportType { get; set; } = "Revenue"; // Revenue/CustomerRetention/EmployeePerformance/ServicePopularity

        [Column("start_date")]
        [DataType(DataType.Date)]
        [Required]
        public DateTime StartDate { get; set; }

        [Column("end_date")]
        [DataType(DataType.Date)]
        [Required]
        public DateTime EndDate { get; set; }

        [Column("file_path")]
        [StringLength(500)]
        public string? FilePath { get; set; }

        [Column("date_generated")]
        public DateTime DateGenerated { get; set; } = DateTime.Now;
    }
}

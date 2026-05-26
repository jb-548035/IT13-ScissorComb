using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ScissorCombApp.Models
{
    [Table("EmployeeSchedules")]
    public class EmployeeSchedule
    {
        [Key]
        [Column("schedule_id")]
        public int ScheduleId { get; set; }

        [Column("employee_id")]
        [Required]
        public int EmployeeId { get; set; }

        [Column("work_date")]
        [DataType(DataType.Date)]
        [Required]
        public DateTime WorkDate { get; set; }

        [Column("start_time")]
        [Required]
        public TimeSpan StartTime { get; set; }

        [Column("end_time")]
        [Required]
        public TimeSpan EndTime { get; set; }

        [Column("shift_type")]
        [StringLength(20)]
        public string ShiftType { get; set; } = "Morning"; // Morning/Afternoon/Evening/FullDay

        [Column("status")]
        [StringLength(20)]
        public string Status { get; set; } = "Scheduled"; // Scheduled/OnLeave/Break/Holiday

        // Navigation properties
        [ForeignKey("EmployeeId")]
        public virtual Employee Employee { get; set; } = null!;
    }
}

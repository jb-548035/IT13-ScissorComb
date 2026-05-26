using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ScissorCombApp.Models
{
    [Table("Employees")]
    public class Employee
    {
        [Key]
        [Column("employee_id")]
        public int EmployeeId { get; set; }

        [Column("user_id")]
        [Required]
        public int UserId { get; set; }

        [Column("firstname")]
        [StringLength(50)]
        [Required(ErrorMessage = "First name is required.")]
        public string Firstname { get; set; } = string.Empty;

        [Column("middlename")]
        [StringLength(50)]
        public string? Middlename { get; set; }

        [Column("lastname")]
        [StringLength(50)]
        [Required(ErrorMessage = "Last name is required.")]
        public string Lastname { get; set; } = string.Empty;

        [Column("contactnum")]
        [StringLength(20)]
        [Required(ErrorMessage = "Contact number is required.")]
        public string Contactnum { get; set; } = string.Empty;

        [Column("status")]
        [StringLength(20)]
        public string Status { get; set; } = "Active"; // Active/Inactive/OnLeave/Terminated

        [Column("specialization")]
        [StringLength(100)]
        public string? Specialization { get; set; }

        [Column("commission_rate", TypeName = "decimal(5, 2)")]
        public decimal CommissionRate { get; set; } = 0.00m;

        [Column("hire_date")]
        [DataType(DataType.Date)]
        public DateTime HireDate { get; set; } = DateTime.Now;

        [Column("is_deleted")]
        public bool IsDeleted { get; set; } = false;

        // Navigation properties
        [ForeignKey("UserId")]
        public virtual User User { get; set; } = null!;

        public virtual ICollection<EmployeeSchedule> Schedules { get; set; } = new List<EmployeeSchedule>();
        public virtual ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();
        public virtual ICollection<CustomerInteraction> CustomerInteractions { get; set; } = new List<CustomerInteraction>();
        public virtual ICollection<SupportTicket> SupportTickets { get; set; } = new List<SupportTicket>();

        [NotMapped]
        public string FullName => $"{Firstname} {(string.IsNullOrEmpty(Middlename) ? "" : Middlename + " ")}{Lastname}";
    }
}

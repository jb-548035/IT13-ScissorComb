using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ScissorCombApp.Models
{
    [Table("Admins")]
    public class Admin
    {
        [Key]
        [Column("admin_id")]
        public int AdminId { get; set; }

        [Column("identity_user_id")]
        [StringLength(450)]
        public string? IdentityUserId { get; set; }

        [Column("email")]
        [StringLength(100)]
        [Required(ErrorMessage = "Email is required.")]
        [EmailAddress(ErrorMessage = "Invalid email address.")]
        public string Email { get; set; } = string.Empty;

        [Column("password_hash")]
        [StringLength(255)]
        [Required(ErrorMessage = "Password hash is required.")]
        public string PasswordHash { get; set; } = string.Empty;

        [Column("role")]
        [StringLength(30)]
        public string Role { get; set; } = "Receptionist"; // SuperAdmin/Manager/Receptionist

        [Column("last_login")]
        public DateTime? LastLogin { get; set; }
    }
}

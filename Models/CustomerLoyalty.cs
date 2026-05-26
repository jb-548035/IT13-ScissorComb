using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ScissorCombApp.Models
{
    [Table("CustomerLoyalty")]
    public class CustomerLoyalty
    {
        [Key]
        [Column("loyalty_id")]
        public int LoyaltyId { get; set; }

        [Column("user_id")]
        [Required]
        public int UserId { get; set; }

        [Column("total_visits")]
        public int TotalVisits { get; set; } = 0;

        [Column("total_points_earned")]
        public int TotalPointsEarned { get; set; } = 0;

        [Column("total_points_redeemed")]
        public int TotalPointsRedeemed { get; set; } = 0;

        [Column("loyalty_level")]
        [StringLength(20)]
        public string LoyaltyLevel { get; set; } = "Bronze"; // Bronze/Silver/Gold/Platinum

        [Column("level_achieved_date")]
        public DateTime LevelAchievedDate { get; set; } = DateTime.Now;

        [Column("last_updated")]
        public DateTime LastUpdated { get; set; } = DateTime.Now;

        // Navigation properties
        [ForeignKey("UserId")]
        public virtual User User { get; set; } = null!;
    }
}

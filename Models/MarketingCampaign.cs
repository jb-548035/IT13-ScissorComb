using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ScissorCombApp.Models
{
    [Table("MarketingCampaigns")]
    public class MarketingCampaign
    {
        [Key]
        [Column("campaign_id")]
        public int CampaignId { get; set; }

        [Column("campaign_name")]
        [StringLength(100)]
        [Required(ErrorMessage = "Campaign name is required.")]
        public string CampaignName { get; set; } = string.Empty;

        [Column("campaign_type")]
        [StringLength(30)]
        [Required(ErrorMessage = "Campaign type is required.")]
        public string CampaignType { get; set; } = "Promotion"; // Promotion/Loyalty/ReEngagement/Birthday

        [Column("start_date")]
        [DataType(DataType.Date)]
        [Required(ErrorMessage = "Start date is required.")]
        public DateTime StartDate { get; set; } = DateTime.Today;

        [Column("end_date")]
        [DataType(DataType.Date)]
        [Required(ErrorMessage = "End date is required.")]
        public DateTime EndDate { get; set; } = DateTime.Today.AddDays(30);

        [Column("discount_percentage", TypeName = "decimal(5, 2)")]
        [Range(0, 100, ErrorMessage = "Discount must be between 0 and 100.")]
        public decimal? DiscountPercentage { get; set; }

        [Column("offer_details")]
        public string? OfferDetails { get; set; }

        [Column("budget", TypeName = "decimal(10, 2)")]
        public decimal? Budget { get; set; }

        [Column("roi_percentage", TypeName = "decimal(10, 2)")]
        public decimal? RoiPercentage { get; set; }

        // Navigation properties
        public virtual ICollection<CampaignTarget> CampaignTargets { get; set; } = new List<CampaignTarget>();
    }
}

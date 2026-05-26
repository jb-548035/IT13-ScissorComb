using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ScissorCombApp.Models
{
    [Table("CampaignTargets")]
    public class CampaignTarget
    {
        [Key]
        [Column("target_id")]
        public int TargetId { get; set; }

        [Column("campaign_id")]
        [Required]
        public int CampaignId { get; set; }

        [Column("segment_id")]
        [Required]
        public int SegmentId { get; set; }

        [Column("sent_at")]
        public DateTime? SentAt { get; set; }

        [Column("reached_count")]
        public int ReachedCount { get; set; } = 0;

        [Column("conversion_count")]
        public int ConversionCount { get; set; } = 0;

        // Navigation properties
        [ForeignKey("CampaignId")]
        public virtual MarketingCampaign Campaign { get; set; } = null!;

        [ForeignKey("SegmentId")]
        public virtual CustomerSegment Segment { get; set; } = null!;
    }
}

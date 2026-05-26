using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ScissorCombApp.Models
{
    [Table("CustomerSegments")]
    public class CustomerSegment
    {
        [Key]
        [Column("segment_id")]
        public int SegmentId { get; set; }

        [Column("segment_name")]
        [StringLength(100)]
        [Required(ErrorMessage = "Segment name is required.")]
        public string SegmentName { get; set; } = string.Empty;

        [Column("criteria")]
        [Required]
        public string Criteria { get; set; } = "{}"; // JSON string

        [Column("customer_count")]
        public int CustomerCount { get; set; } = 0;

        [Column("is_active")]
        public bool IsActive { get; set; } = true;

        // Navigation properties
        public virtual ICollection<CampaignTarget> CampaignTargets { get; set; } = new List<CampaignTarget>();
    }
}

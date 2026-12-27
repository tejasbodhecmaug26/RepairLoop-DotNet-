using System.ComponentModel.DataAnnotations;

namespace RepairLoop.Models
{
    public class RepairRequest
    {
        [Key]
        public int RequestId { get; set; }

        public int CustomerId { get; set; }

        [Required]
        [StringLength(50)]
        public string DeviceType { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        public string Brand { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string DeviceModel { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string IssueType { get; set; } = string.Empty;

        [Required]
        [StringLength(1000, MinimumLength = 10)]
        public string Description { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        public string City { get; set; } = string.Empty;

        [Required]
        [StringLength(6)]
        [RegularExpression(@"^[1-9][0-9]{5}$")]
        public string PinCode { get; set; } = string.Empty;

        [Required]
        [Range(-90.0, 90.0)]
        public double? Latitude { get; set; }

        [Required]
        [Range(-180.0, 180.0)]
        public double? Longitude { get; set; }

        [Required]
        [StringLength(20)]
        public string Status { get; set; } = "Open";

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public User Customer { get; set; } = null!;
    }
}
using System.ComponentModel.DataAnnotations;

namespace RepairLoop.Models
{
    public class RepairShop
    {
        [Key]
        public int ShopId { get; set; }

        public int OwnerId { get; set; }

        [Required]
        [StringLength(100, MinimumLength = 2)]
        public string ShopName { get; set; } = string.Empty;

        [Required]
        [StringLength(10)]
        [RegularExpression(@"^[6-9][0-9]{9}$")]
        public string MobileNumber { get; set; } = string.Empty;

        [Required]
        [StringLength(250, MinimumLength = 10)]
        public string Address { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        public string City { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        public string State { get; set; } = string.Empty;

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
        [StringLength(250)]
        public string Specialization { get; set; } = string.Empty;

        [StringLength(500)]
        public string? Description { get; set; }

        [Required]
        [StringLength(20)]
        public string VerificationStatus { get; set; } = "Pending";

        public User Owner { get; set; } = null!;
    }
}
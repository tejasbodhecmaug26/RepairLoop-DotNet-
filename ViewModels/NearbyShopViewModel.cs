using Microsoft.AspNetCore.Mvc.ModelBinding;
using System.ComponentModel.DataAnnotations;

namespace RepairLoop.ViewModels
{
    public class NearbyShopViewModel
    {
        public int ShopId { get; set; }

        public string ShopName { get; set; } = "";

        public string Address { get; set; } = "";

        public string City { get; set; } = "";

        public string Specialization { get; set; } = "";

        public double Latitude { get; set; }

        public double Longitude { get; set; }

        public double DistanceKm { get; set; }
    }

    public class NearbyShopSearchViewModel
    {
        [Required(ErrorMessage = "Please select your location.")]
        [Range(-90.0, 90.0)]
        public double? Latitude { get; set; }

        [Required(ErrorMessage = "Please select your location.")]
        [Range(-180.0, 180.0)]
        public double? Longitude { get; set; }

        [Range(1, 50)]
        public int RadiusKm { get; set; } = 10;

        [BindNever]
        public bool HasSearched { get; set; }

        [BindNever]
        public List<NearbyShopViewModel> Results { get; set; }
            = new List<NearbyShopViewModel>();
    }
}
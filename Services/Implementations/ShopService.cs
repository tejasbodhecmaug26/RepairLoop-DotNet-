using Microsoft.EntityFrameworkCore;
using Microsoft.Data.SqlClient;
using RepairLoop.Enums;
using RepairLoop.Models;
using RepairLoop.Repositories.Interfaces;
using RepairLoop.Services.Interfaces;
using RepairLoop.ViewModels;

namespace RepairLoop.Services.Implementations
{
    public class ShopService : IShopService
    {
        private readonly IShopRepository _repository;

        public ShopService(IShopRepository repository)
        {
            _repository = repository;
        }

        public async Task<ShopDashboardViewModel> GetDashboardAsync(
            int ownerId, string ownerName)
        {
            var shop = await _repository
                .GetShopByOwnerIdAsync(ownerId);

            return new ShopDashboardViewModel
            {
                OwnerName = ownerName,
                HasShop = shop != null,
                ShopId = shop?.ShopId,
                ShopName = shop?.ShopName,
                City = shop?.City,
                VerificationStatus = shop?.VerificationStatus
            };
        }

        public async Task<(bool Success, string Message)>
            RegisterShopAsync(
                int ownerId, RepairShopViewModel model)
        {
            var existingShop = await _repository
                .GetShopByOwnerIdAsync(ownerId);

            if (existingShop != null)
            {
                return (false,
                    "You have already registered a repair shop.");
            }

            if (!model.ShopName.Any(char.IsLetter))
            {
                return (false, "Please enter a valid shop name.");
            }

            var shop = new RepairShop
            {
                OwnerId = ownerId,
                ShopName = model.ShopName.Trim(),
                MobileNumber = model.MobileNumber.Trim(),
                Address = model.Address.Trim(),
                City = model.City.Trim(),
                State = model.State.Trim(),
                PinCode = model.PinCode.Trim(),
                Latitude = model.Latitude,
                Longitude = model.Longitude,
                Specialization = model.Specialization.Trim(),
                Description = model.Description?.Trim(),
                VerificationStatus =
                    VerificationStatus.Pending.ToString()
            };

            try
            {
                await _repository.RegisterShopAsync(shop);
            }
            catch (DbUpdateException ex)
                when (ex.InnerException is SqlException sqlEx
                    && (sqlEx.Number == 2601 ||
                        sqlEx.Number == 2627))
            {
                return (false,
                    "A conflicting shop record already exists.");
            }

            return (true,
                "Shop registered successfully. Waiting for Admin approval.");
        }
    }
}
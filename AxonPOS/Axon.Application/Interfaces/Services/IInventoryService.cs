using Axon.Domain.Entities;
using System.Threading.Tasks;

namespace Axon.Application.Interfaces.Services
{
    public interface IInventoryService
    {
        Task DeductStockAsync(int productId, int quantity, string referenceNumber);
        Task AddStockAsync(int productId, int quantity, string referenceNumber);
        Task<bool> CheckAvailabilityAsync(int productId, int requiredQuantity);
    }
}

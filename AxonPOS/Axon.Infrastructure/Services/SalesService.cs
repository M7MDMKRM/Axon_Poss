using Axon.Application.Interfaces.Repositories;
using Axon.Application.Interfaces.Services;
using Axon.Domain.Entities;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Axon.Infrastructure.Services
{
    public class SalesService : ISalesService
    {
        private readonly IRepository<Sale> _saleRepository;
        private readonly IRepository<Return> _returnRepository;
        private readonly IInventoryService _inventoryService;

        public SalesService(
            IRepository<Sale> saleRepository, 
            IRepository<Return> returnRepository,
            IInventoryService inventoryService)
        {
            _saleRepository = saleRepository;
            _returnRepository = returnRepository;
            _inventoryService = inventoryService;
        }

        public async Task<decimal> CalculateProfitAsync(Sale sale)
        {
            // Simplified calculation
            return sale.Total - sale.LineItems.Sum(li => li.Quantity * 0m); // In a real system, track cost per product.
        }

        public async Task<string> GenerateInvoiceNumberAsync()
        {
            return $"INV-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid().ToString().Substring(0, 5).ToUpper()}";
        }

        public async Task<Return> ProcessReturnAsync(Return saleReturn)
        {
            var addedReturn = await _returnRepository.AddAsync(saleReturn);

            // Handle restock
            foreach (var item in saleReturn.ReturnLineItems.Where(li => li.RestockToInventory))
            {
                await _inventoryService.AddStockAsync(item.SaleLineItem.ProductId, item.QuantityReturned, $"Return {saleReturn.Id}");
            }

            return addedReturn;
        }

        public async Task<Sale> ProcessSaleAsync(Sale sale)
        {
            var addedSale = await _saleRepository.AddAsync(sale);

            // Deduct stock
            foreach (var item in sale.LineItems)
            {
                await _inventoryService.DeductStockAsync(item.ProductId, (int)item.Quantity, $"Sale {addedSale.Id}");
            }

            return addedSale;
        }
    }
}

using Microsoft.EntityFrameworkCore;

using StockManagementApi.Interfaces;

using StockManagementApi.Models;

namespace StockManagementApi.Services
{
    public class PeripheralService : IPeripheralService
    {
        private readonly AppDbContext _context;

        public PeripheralService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Peripheral>> GetAllAsync()
        {
            return await _context.Peripherals.ToListAsync();
        }

        public async Task<Peripheral?> GetByIdAsync(int id)
        {
            return await _context.Peripherals.FindAsync(id);
        }

        public async Task<Peripheral> CreateAsync(Peripheral peripheral)
        {
            _context.Peripherals.Add(peripheral);
            await _context.SaveChangesAsync();
            return peripheral;
        }

        public async Task<bool> UpdateAsync(int id, Peripheral peripheral)
        {
            var existing = await _context.Peripherals.FindAsync(id);
            if (existing == null) return false;

            existing.Name = peripheral.Name;
            existing.Category = peripheral.Category;
            existing.Price = peripheral.Price;
            existing.QuantityInStock = peripheral.QuantityInStock;
            existing.AddedDate = peripheral.AddedDate;

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var existing = await _context.Peripherals.FindAsync(id);
            if (existing == null) return false;

            _context.Peripherals.Remove(existing);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}

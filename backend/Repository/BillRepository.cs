using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using backend.Data;
using backend.Models;

namespace backend.Repository
{
    public class BillRepository : IBillRepository
    {
        private readonly MedicalStoreDbContext _context;

        public BillRepository(MedicalStoreDbContext context)
        {
            _context = context;
        }

        public async Task<Bill> AddAsync(Bill bill)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                bill.BillDate = DateTime.Now; // Use local time for billing.
                
                // Process each item and adjust medicine stocks
                foreach (var item in bill.BillItems)
                {
                    var medicine = await _context.Medicines.FindAsync(item.MedicineId);
                    if (medicine != null)
                    {
                        if (medicine.Quantity < item.Quantity)
                        {
                            throw new InvalidOperationException($"Insufficient stock for medicine: {medicine.MedicineName}. Available: {medicine.Quantity}, Requested: {item.Quantity}");
                        }
                        
                        // Deduct stock
                        medicine.Quantity -= item.Quantity;
                        medicine.UpdatedAt = DateTime.UtcNow;
                        _context.Medicines.Update(medicine);
                    }
                }

                // Add the bill first (this will also add all BillItems because they are in the bill.BillItems collection)
                _context.Bills.Add(bill);
                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                return bill;
            }
            catch (Exception)
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        public async Task<IEnumerable<Bill>> GetAllAsync()
        {
            return await _context.Bills
                .Include(b => b.BillItems)
                .ThenInclude(bi => bi.Medicine)
                .OrderByDescending(b => b.BillDate)
                .ToListAsync();
        }

        public async Task<Bill?> GetByIdAsync(int id)
        {
            return await _context.Bills
                .Include(b => b.BillItems)
                .ThenInclude(bi => bi.Medicine)
                .FirstOrDefaultAsync(b => b.Id == id);
        }

        public async Task<IEnumerable<Bill>> GetBillsByDateRangeAsync(DateTime start, DateTime end)
        {
            return await _context.Bills
                .Include(b => b.BillItems)
                .ThenInclude(bi => bi.Medicine)
                .Where(b => b.BillDate >= start && b.BillDate <= end)
                .OrderByDescending(b => b.BillDate)
                .ToListAsync();
        }

        public async Task<decimal> GetTotalSalesByDateRangeAsync(DateTime start, DateTime end)
        {
            return await _context.Bills
                .Where(b => b.BillDate >= start && b.BillDate <= end)
                .SumAsync(b => b.GrandTotal);
        }

        public async Task<IEnumerable<object>> GetMedicineWiseSalesAsync()
        {
            var sales = await _context.BillItems
                .Include(bi => bi.Medicine)
                .GroupBy(bi => new { bi.MedicineId, bi.Medicine!.MedicineName })
                .Select(g => new
                {
                    MedicineId = g.Key.MedicineId,
                    MedicineName = g.Key.MedicineName,
                    TotalQuantitySold = g.Sum(x => x.Quantity),
                    TotalRevenue = g.Sum(x => x.Total)
                })
                .OrderByDescending(x => x.TotalQuantitySold)
                .ToListAsync();

            return sales.Cast<object>();
        }
    }
}

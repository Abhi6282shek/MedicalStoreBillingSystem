using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using backend.Data;
using backend.Models;

namespace backend.Repository
{
    public class MedicineRepository : IMedicineRepository
    {
        private readonly MedicalStoreDbContext _context;

        public MedicineRepository(MedicalStoreDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Medicine>> GetAllAsync()
        {
            return await _context.Medicines.ToListAsync();
        }

        public async Task<Medicine?> GetByIdAsync(int id)
        {
            return await _context.Medicines.FindAsync(id);
        }

        public async Task<Medicine> AddAsync(Medicine medicine)
        {
            medicine.CreatedAt = DateTime.UtcNow;
            medicine.UpdatedAt = DateTime.UtcNow;
            _context.Medicines.Add(medicine);
            await _context.SaveChangesAsync();
            return medicine;
        }

        public async Task<Medicine?> UpdateAsync(Medicine medicine)
        {
            var existing = await _context.Medicines.FindAsync(medicine.Id);
            if (existing == null) return null;

            existing.MedicineName = medicine.MedicineName;
            existing.Category = medicine.Category;
            existing.Disease = medicine.Disease;
            existing.Company = medicine.Company;
            existing.BatchNumber = medicine.BatchNumber;
            existing.ManufactureDate = medicine.ManufactureDate;
            existing.ExpiryDate = medicine.ExpiryDate;
            existing.Price = medicine.Price;
            existing.Quantity = medicine.Quantity;
            existing.Description = medicine.Description;
            existing.Barcode = medicine.Barcode;
            existing.Image = medicine.Image;
            existing.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return existing;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var medicine = await _context.Medicines.FindAsync(id);
            if (medicine == null) return false;

            _context.Medicines.Remove(medicine);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<IEnumerable<Medicine>> SearchAsync(string query)
        {
            if (string.IsNullOrWhiteSpace(query))
                return await GetAllAsync();

            query = query.ToLower();
            return await _context.Medicines
                .Where(m => m.MedicineName.ToLower().Contains(query) ||
                            (m.Company != null && m.Company.ToLower().Contains(query)) ||
                            m.Category.ToLower().Contains(query) ||
                            (m.Disease != null && m.Disease.ToLower().Contains(query)) ||
                            (m.Barcode != null && m.Barcode.Contains(query)) ||
                            (m.BatchNumber != null && m.BatchNumber.ToLower().Contains(query)))
                .ToListAsync();
        }

        public async Task<IEnumerable<Medicine>> FilterAsync(string? category, string? disease, string? company, string? stockStatus)
        {
            var query = _context.Medicines.AsQueryable();

            if (!string.IsNullOrWhiteSpace(category))
                query = query.Where(m => m.Category == category);

            if (!string.IsNullOrWhiteSpace(disease))
                query = query.Where(m => m.Disease != null && m.Disease == disease);

            if (!string.IsNullOrWhiteSpace(company))
                query = query.Where(m => m.Company != null && m.Company == company);

            if (!string.IsNullOrWhiteSpace(stockStatus))
            {
                var today = DateTime.Today;
                var nearExpiryLimit = today.AddDays(30);

                if (stockStatus == "LowStock")
                {
                    query = query.Where(m => m.Quantity > 0 && m.Quantity <= 10);
                }
                else if (stockStatus == "OutOfStock")
                {
                    query = query.Where(m => m.Quantity == 0);
                }
                else if (stockStatus == "Expired")
                {
                    query = query.Where(m => m.ExpiryDate != null && m.ExpiryDate < today);
                }
                else if (stockStatus == "NearExpiry")
                {
                    query = query.Where(m => m.ExpiryDate != null && m.ExpiryDate >= today && m.ExpiryDate <= nearExpiryLimit);
                }
                else if (stockStatus == "Available")
                {
                    query = query.Where(m => m.Quantity > 0);
                }
            }

            return await query.ToListAsync();
        }

        public async Task<IEnumerable<Medicine>> SortAsync(string sortBy, bool ascending = true)
        {
            var query = _context.Medicines.AsQueryable();

            if (ascending)
            {
                query = sortBy.ToLower() switch
                {
                    "price" => query.OrderBy(m => m.Price),
                    "expiry" => query.OrderBy(m => m.ExpiryDate),
                    "expirydate" => query.OrderBy(m => m.ExpiryDate),
                    "stock" => query.OrderBy(m => m.Quantity),
                    "quantity" => query.OrderBy(m => m.Quantity),
                    "category" => query.OrderBy(m => m.Category),
                    _ => query.OrderBy(m => m.MedicineName)
                };
            }
            else
            {
                query = sortBy.ToLower() switch
                {
                    "price" => query.OrderByDescending(m => m.Price),
                    "expiry" => query.OrderByDescending(m => m.ExpiryDate),
                    "expirydate" => query.OrderByDescending(m => m.ExpiryDate),
                    "stock" => query.OrderByDescending(m => m.Quantity),
                    "quantity" => query.OrderByDescending(m => m.Quantity),
                    "category" => query.OrderByDescending(m => m.Category),
                    _ => query.OrderByDescending(m => m.MedicineName)
                };
            }

            return await query.ToListAsync();
        }

        public async Task<bool> ExistsByNameAsync(string name, int excludeId = 0)
        {
            return await _context.Medicines.AnyAsync(m => m.MedicineName.ToLower() == name.ToLower() && m.Id != excludeId);
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using backend.Models;
using backend.Repository;

namespace backend.Services
{
    public class BillService : IBillService
    {
        private readonly IBillRepository _billRepository;
        private readonly IMedicineRepository _medicineRepository;

        public BillService(IBillRepository billRepository, IMedicineRepository medicineRepository)
        {
            _billRepository = billRepository;
            _medicineRepository = medicineRepository;
        }

        public async Task<Bill> SaveBillAsync(Bill bill)
        {
            return await _billRepository.AddAsync(bill);
        }

        public async Task<IEnumerable<Bill>> GetAllBillsAsync()
        {
            return await _billRepository.GetAllAsync();
        }

        public async Task<Bill?> GetBillByIdAsync(int id)
        {
            return await _billRepository.GetByIdAsync(id);
        }

        public async Task<IEnumerable<Bill>> GetBillsByDateRangeAsync(DateTime start, DateTime end)
        {
            return await _billRepository.GetBillsByDateRangeAsync(start, end);
        }

        public async Task<decimal> GetTotalSalesByDateRangeAsync(DateTime start, DateTime end)
        {
            return await _billRepository.GetTotalSalesByDateRangeAsync(start, end);
        }

        public async Task<IEnumerable<object>> GetMedicineWiseSalesAsync()
        {
            return await _billRepository.GetMedicineWiseSalesAsync();
        }

        public async Task<object> GetDashboardStatsAsync()
        {
            var medicines = await _medicineRepository.GetAllAsync();
            var bills = await _billRepository.GetAllAsync();

            int totalMedicines = medicines.Count();
            int lowStock = medicines.Count(m => m.Quantity > 0 && m.Quantity <= 10);
            int outOfStock = medicines.Count(m => m.Quantity == 0);

            var today = DateTime.Today;
            var startOfMonth = new DateTime(today.Year, today.Month, 1);

            decimal todaySales = bills.Where(b => b.BillDate.Date == today).Sum(b => b.GrandTotal);
            decimal monthlySales = bills.Where(b => b.BillDate >= startOfMonth).Sum(b => b.GrandTotal);

            var recentBills = bills.Take(5).Select(b => new {
                b.Id,
                b.CustomerName,
                b.GrandTotal,
                BillDate = b.BillDate.ToString("yyyy-MM-dd HH:mm"),
                b.PaymentMethod
            });

            // Auto-generate some recent activities based on system data
            var recentActivities = new List<object>();
            
            // Out of stock alert
            var oosMeds = medicines.Where(m => m.Quantity == 0).Take(2);
            foreach (var med in oosMeds)
            {
                recentActivities.Add(new {
                    title = "Out of Stock Warning",
                    desc = $"{med.MedicineName} is completely out of stock!",
                    time = "Alert",
                    type = "danger"
                });
            }

            // Low stock alert
            var lowMeds = medicines.Where(m => m.Quantity > 0 && m.Quantity <= 10).Take(2);
            foreach (var med in lowMeds)
            {
                recentActivities.Add(new {
                    title = "Low Stock Warning",
                    desc = $"{med.MedicineName} has only {med.Quantity} left in stock.",
                    time = "Warning",
                    type = "warning"
                });
            }

            // Near expiry alert
            var nearExpiryLimit = today.AddDays(30);
            var nearExpiryMeds = medicines.Where(m => m.ExpiryDate != null && m.ExpiryDate >= today && m.ExpiryDate <= nearExpiryLimit).Take(2);
            foreach (var med in nearExpiryMeds)
            {
                recentActivities.Add(new {
                    title = "Expiry Warning",
                    desc = $"{med.MedicineName} (Batch: {med.BatchNumber}) expires on {med.ExpiryDate?.ToString("yyyy-MM-dd")}.",
                    time = "Expiry",
                    type = "warning"
                });
            }

            // Recent sales activities
            var recentSales = bills.Take(3);
            foreach (var bill in recentSales)
            {
                recentActivities.Add(new {
                    title = "New Bill Generated",
                    desc = $"Bill #{bill.Id} for {bill.CustomerName} - Total: ₹{bill.GrandTotal}",
                    time = bill.BillDate.ToString("hh:mm tt"),
                    type = "success"
                });
            }

            return new
            {
                totalMedicines,
                lowStock,
                outOfStock,
                todaySales,
                monthlySales,
                recentBills,
                recentActivities = recentActivities.Take(6) // limit to 6 activities
            };
        }

        public async Task<IEnumerable<object>> GetSalesReportAsync(string type)
        {
            var bills = await _billRepository.GetAllAsync();
            var today = DateTime.Today;

            if (type.ToLower() == "daily")
            {
                return bills.Where(b => b.BillDate.Date == today)
                    .Select(b => new { b.Id, b.CustomerName, b.BillDate, b.GrandTotal, b.PaymentMethod });
            }
            else if (type.ToLower() == "weekly")
            {
                var startOfWeek = today.AddDays(-(int)today.DayOfWeek);
                return bills.Where(b => b.BillDate.Date >= startOfWeek)
                    .Select(b => new { b.Id, b.CustomerName, b.BillDate, b.GrandTotal, b.PaymentMethod });
            }
            else if (type.ToLower() == "monthly")
            {
                var startOfMonth = new DateTime(today.Year, today.Month, 1);
                return bills.Where(b => b.BillDate.Date >= startOfMonth)
                    .Select(b => new { b.Id, b.CustomerName, b.BillDate, b.GrandTotal, b.PaymentMethod });
            }
            else if (type.ToLower() == "yearly")
            {
                var startOfYear = new DateTime(today.Year, 1, 1);
                return bills.Where(b => b.BillDate.Date >= startOfYear)
                    .Select(b => new { b.Id, b.CustomerName, b.BillDate, b.GrandTotal, b.PaymentMethod });
            }

            return bills.Select(b => new { b.Id, b.CustomerName, b.BillDate, b.GrandTotal, b.PaymentMethod });
        }
    }
}

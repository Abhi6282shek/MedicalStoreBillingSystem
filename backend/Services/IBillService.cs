using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using backend.Models;

namespace backend.Services
{
    public interface IBillService
    {
        Task<Bill> SaveBillAsync(Bill bill);
        Task<IEnumerable<Bill>> GetAllBillsAsync();
        Task<Bill?> GetBillByIdAsync(int id);
        Task<IEnumerable<Bill>> GetBillsByDateRangeAsync(DateTime start, DateTime end);
        Task<decimal> GetTotalSalesByDateRangeAsync(DateTime start, DateTime end);
        Task<IEnumerable<object>> GetMedicineWiseSalesAsync();
        Task<object> GetDashboardStatsAsync();
        Task<IEnumerable<object>> GetSalesReportAsync(string type);
    }
}

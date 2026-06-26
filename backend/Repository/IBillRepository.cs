using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using backend.Models;

namespace backend.Repository
{
    public interface IBillRepository
    {
        Task<Bill> AddAsync(Bill bill);
        Task<IEnumerable<Bill>> GetAllAsync();
        Task<Bill?> GetByIdAsync(int id);
        Task<IEnumerable<Bill>> GetBillsByDateRangeAsync(DateTime start, DateTime end);
        Task<decimal> GetTotalSalesByDateRangeAsync(DateTime start, DateTime end);
        Task<IEnumerable<object>> GetMedicineWiseSalesAsync();
    }
}

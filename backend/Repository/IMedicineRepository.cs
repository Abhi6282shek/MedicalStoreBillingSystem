using System.Collections.Generic;
using System.Threading.Tasks;
using backend.Models;

namespace backend.Repository
{
    public interface IMedicineRepository
    {
        Task<IEnumerable<Medicine>> GetAllAsync();
        Task<Medicine?> GetByIdAsync(int id);
        Task<Medicine> AddAsync(Medicine medicine);
        Task<Medicine?> UpdateAsync(Medicine medicine);
        Task<bool> DeleteAsync(int id);
        Task<IEnumerable<Medicine>> SearchAsync(string query);
        Task<IEnumerable<Medicine>> FilterAsync(string? category, string? disease, string? company, string? stockStatus);
        Task<IEnumerable<Medicine>> SortAsync(string sortBy, bool ascending = true);
        Task<bool> ExistsByNameAsync(string name, int excludeId = 0);
    }
}

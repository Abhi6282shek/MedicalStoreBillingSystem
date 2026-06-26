using System.Collections.Generic;
using System.Threading.Tasks;
using backend.Models;

namespace backend.Services
{
    public interface IMedicineService
    {
        Task<IEnumerable<Medicine>> GetAllMedicinesAsync();
        Task<Medicine?> GetMedicineByIdAsync(int id);
        Task<Medicine> AddMedicineAsync(Medicine medicine);
        Task<Medicine?> UpdateMedicineAsync(Medicine medicine);
        Task<bool> DeleteMedicineAsync(int id);
        Task<IEnumerable<Medicine>> SearchMedicinesAsync(string query);
        Task<IEnumerable<Medicine>> FilterMedicinesAsync(string? category, string? disease, string? company, string? stockStatus);
        Task<IEnumerable<Medicine>> SortMedicinesAsync(string sortBy, bool ascending = true);
        Task<bool> ExistsByNameAsync(string name, int excludeId = 0);
    }
}

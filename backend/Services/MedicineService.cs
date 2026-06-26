using System.Collections.Generic;
using System.Threading.Tasks;
using backend.Models;
using backend.Repository;

namespace backend.Services
{
    public class MedicineService : IMedicineService
    {
        private readonly IMedicineRepository _medicineRepository;

        public MedicineService(IMedicineRepository medicineRepository)
        {
            _medicineRepository = medicineRepository;
        }

        public async Task<IEnumerable<Medicine>> GetAllMedicinesAsync()
        {
            return await _medicineRepository.GetAllAsync();
        }

        public async Task<Medicine?> GetMedicineByIdAsync(int id)
        {
            return await _medicineRepository.GetByIdAsync(id);
        }

        public async Task<Medicine> AddMedicineAsync(Medicine medicine)
        {
            return await _medicineRepository.AddAsync(medicine);
        }

        public async Task<Medicine?> UpdateMedicineAsync(Medicine medicine)
        {
            return await _medicineRepository.UpdateAsync(medicine);
        }

        public async Task<bool> DeleteMedicineAsync(int id)
        {
            return await _medicineRepository.DeleteAsync(id);
        }

        public async Task<IEnumerable<Medicine>> SearchMedicinesAsync(string query)
        {
            return await _medicineRepository.SearchAsync(query);
        }

        public async Task<IEnumerable<Medicine>> FilterMedicinesAsync(string? category, string? disease, string? company, string? stockStatus)
        {
            return await _medicineRepository.FilterAsync(category, disease, company, stockStatus);
        }

        public async Task<IEnumerable<Medicine>> SortMedicinesAsync(string sortBy, bool ascending = true)
        {
            return await _medicineRepository.SortAsync(sortBy, ascending);
        }

        public async Task<bool> ExistsByNameAsync(string name, int excludeId = 0)
        {
            return await _medicineRepository.ExistsByNameAsync(name, excludeId);
        }
    }
}

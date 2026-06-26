using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using backend.Models;
using backend.Services;

namespace backend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MedicineController : ControllerBase
    {
        private readonly IMedicineService _medicineService;

        public MedicineController(IMedicineService medicineService)
        {
            _medicineService = medicineService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var medicines = await _medicineService.GetAllMedicinesAsync();
            return Ok(medicines);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var medicine = await _medicineService.GetMedicineByIdAsync(id);
            if (medicine == null)
            {
                return NotFound(new { message = "Medicine not found." });
            }
            return Ok(medicine);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] Medicine medicine)
        {
            if (medicine == null)
            {
                return BadRequest(new { message = "Medicine data is required." });
            }

            // Validations
            if (string.IsNullOrWhiteSpace(medicine.MedicineName))
                return BadRequest(new { message = "Medicine Name cannot be empty." });

            if (string.IsNullOrWhiteSpace(medicine.Category))
                return BadRequest(new { message = "Category cannot be empty." });

            if (medicine.Price < 0)
                return BadRequest(new { message = "Price cannot be negative." });

            if (medicine.Quantity < 0)
                return BadRequest(new { message = "Quantity cannot be negative." });

            if (medicine.ManufactureDate.HasValue && medicine.ExpiryDate.HasValue)
            {
                if (medicine.ManufactureDate.Value >= medicine.ExpiryDate.Value)
                {
                    return BadRequest(new { message = "Expiry Date must be after Manufacture Date." });
                }
            }

            // Duplicate Check
            if (await _medicineService.ExistsByNameAsync(medicine.MedicineName))
            {
                return BadRequest(new { message = $"Medicine '{medicine.MedicineName}' already exists." });
            }

            var created = await _medicineService.AddMedicineAsync(medicine);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] Medicine medicine)
        {
            if (medicine == null || id != medicine.Id)
            {
                return BadRequest(new { message = "Invalid medicine data or ID mismatch." });
            }

            // Validations
            if (string.IsNullOrWhiteSpace(medicine.MedicineName))
                return BadRequest(new { message = "Medicine Name cannot be empty." });

            if (string.IsNullOrWhiteSpace(medicine.Category))
                return BadRequest(new { message = "Category cannot be empty." });

            if (medicine.Price < 0)
                return BadRequest(new { message = "Price cannot be negative." });

            if (medicine.Quantity < 0)
                return BadRequest(new { message = "Quantity cannot be negative." });

            if (medicine.ManufactureDate.HasValue && medicine.ExpiryDate.HasValue)
            {
                if (medicine.ManufactureDate.Value >= medicine.ExpiryDate.Value)
                {
                    return BadRequest(new { message = "Expiry Date must be after Manufacture Date." });
                }
            }

            // Duplicate Check
            if (await _medicineService.ExistsByNameAsync(medicine.MedicineName, id))
            {
                return BadRequest(new { message = $"Another medicine with the name '{medicine.MedicineName}' already exists." });
            }

            var updated = await _medicineService.UpdateMedicineAsync(medicine);
            if (updated == null)
            {
                return NotFound(new { message = "Medicine not found." });
            }

            return Ok(updated);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var success = await _medicineService.DeleteMedicineAsync(id);
            if (!success)
            {
                return NotFound(new { message = "Medicine not found." });
            }
            return Ok(new { message = "Medicine deleted successfully." });
        }

        [HttpGet("search")]
        public async Task<IActionResult> Search([FromQuery] string query)
        {
            var results = await _medicineService.SearchMedicinesAsync(query);
            return Ok(results);
        }

        [HttpGet("filter")]
        public async Task<IActionResult> Filter(
            [FromQuery] string? category, 
            [FromQuery] string? disease, 
            [FromQuery] string? company, 
            [FromQuery] string? stockStatus)
        {
            var results = await _medicineService.FilterMedicinesAsync(category, disease, company, stockStatus);
            return Ok(results);
        }

        [HttpGet("sort")]
        public async Task<IActionResult> Sort([FromQuery] string sortBy, [FromQuery] bool ascending = true)
        {
            var results = await _medicineService.SortMedicinesAsync(sortBy, ascending);
            return Ok(results);
        }
    }
}

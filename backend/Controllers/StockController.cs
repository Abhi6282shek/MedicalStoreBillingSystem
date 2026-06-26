using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using backend.Services;

namespace backend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class StockController : ControllerBase
    {
        private readonly IMedicineService _medicineService;
        private readonly IBillService _billService;

        public StockController(IMedicineService medicineService, IBillService billService)
        {
            _medicineService = medicineService;
            _billService = billService;
        }

        [HttpGet("low")]
        public async Task<IActionResult> GetLowStock()
        {
            var results = await _medicineService.FilterMedicinesAsync(null, null, null, "LowStock");
            return Ok(results);
        }

        [HttpGet("expired")]
        public async Task<IActionResult> GetExpiredStock()
        {
            var results = await _medicineService.FilterMedicinesAsync(null, null, null, "Expired");
            return Ok(results);
        }

        [HttpGet("near-expiry")]
        public async Task<IActionResult> GetNearExpiry()
        {
            var results = await _medicineService.FilterMedicinesAsync(null, null, null, "NearExpiry");
            return Ok(results);
        }

        [HttpGet("out")]
        public async Task<IActionResult> GetOutOfStock()
        {
            var results = await _medicineService.FilterMedicinesAsync(null, null, null, "OutOfStock");
            return Ok(results);
        }

        [HttpPut("update-quantity/{id}")]
        public async Task<IActionResult> UpdateQuantity(int id, [FromBody] UpdateQuantityRequest request)
        {
            var medicine = await _medicineService.GetMedicineByIdAsync(id);
            if (medicine == null)
            {
                return NotFound(new { message = "Medicine not found." });
            }

            if (request.QuantityChange == 0)
            {
                return BadRequest(new { message = "Quantity change cannot be zero." });
            }

            int newQuantity = medicine.Quantity + request.QuantityChange;
            if (newQuantity < 0)
            {
                return BadRequest(new { message = "Stock quantity cannot be negative." });
            }

            medicine.Quantity = newQuantity;
            var updated = await _medicineService.UpdateMedicineAsync(medicine);
            
            return Ok(new { 
                message = "Stock updated successfully.", 
                id = updated!.Id, 
                name = updated.MedicineName, 
                newQuantity = updated.Quantity 
            });
        }

        [HttpGet("dashboard-stats")]
        public async Task<IActionResult> GetDashboardStats()
        {
            var stats = await _billService.GetDashboardStatsAsync();
            return Ok(stats);
        }
    }

    public class UpdateQuantityRequest
    {
        public int QuantityChange { get; set; }
    }
}

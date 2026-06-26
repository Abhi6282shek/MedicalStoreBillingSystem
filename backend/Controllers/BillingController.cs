using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using backend.Models;
using backend.Services;

namespace backend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BillingController : ControllerBase
    {
        private readonly IBillService _billService;

        public BillingController(IBillService billService)
        {
            _billService = billService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var bills = await _billService.GetAllBillsAsync();
            return Ok(bills);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var bill = await _billService.GetBillByIdAsync(id);
            if (bill == null)
            {
                return NotFound(new { message = "Bill not found." });
            }
            return Ok(bill);
        }

        [HttpPost]
        public async Task<IActionResult> SaveBill([FromBody] Bill bill)
        {
            if (bill == null)
            {
                return BadRequest(new { message = "Bill data is required." });
            }

            if (string.IsNullOrWhiteSpace(bill.CustomerName))
            {
                return BadRequest(new { message = "Customer Name cannot be empty." });
            }

            if (bill.BillItems == null || bill.BillItems.Count == 0)
            {
                return BadRequest(new { message = "Bill must contain at least one item." });
            }

            try
            {
                var savedBill = await _billService.SaveBillAsync(bill);
                return CreatedAtAction(nameof(GetById), new { id = savedBill.Id }, savedBill);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred while saving the bill.", details = ex.Message });
            }
        }
    }
}

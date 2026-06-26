using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using backend.Services;

namespace backend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ReportController : ControllerBase
    {
        private readonly IBillService _billService;
        private readonly IMedicineService _medicineService;

        public ReportController(IBillService billService, IMedicineService medicineService)
        {
            _billService = billService;
            _medicineService = medicineService;
        }

        [HttpGet("daily")]
        public async Task<IActionResult> GetDailyReport()
        {
            var data = await _billService.GetSalesReportAsync("daily");
            return Ok(data);
        }

        [HttpGet("weekly")]
        public async Task<IActionResult> GetWeeklyReport()
        {
            var data = await _billService.GetSalesReportAsync("weekly");
            return Ok(data);
        }

        [HttpGet("monthly")]
        public async Task<IActionResult> GetMonthlyReport()
        {
            var data = await _billService.GetSalesReportAsync("monthly");
            return Ok(data);
        }

        [HttpGet("yearly")]
        public async Task<IActionResult> GetYearlyReport()
        {
            var data = await _billService.GetSalesReportAsync("yearly");
            return Ok(data);
        }

        [HttpGet("medicine-wise")]
        public async Task<IActionResult> GetMedicineWiseReport()
        {
            var data = await _billService.GetMedicineWiseSalesAsync();
            return Ok(data);
        }
    }
}

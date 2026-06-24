using ElRehabPrinting.API.DTOs.Accounting;
using ElRehabPrinting.API.DTOs.Common;
using ElRehabPrinting.API.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ElRehabPrinting.API.Controllers
{
    [ApiController]
    [Route("api/v1/accounting")]
    [Authorize(Roles = "Admin,Accountant")]
    public class AccountingController : ControllerBase
    {
        private readonly IAccountingService _service;
        public AccountingController(IAccountingService service) => _service = service;

        [HttpGet("summary")]
        public async Task<IActionResult> GetSummary([FromQuery] DateTime from, [FromQuery] DateTime to)
        {
            var result = await _service.GetSummaryAsync(from, to);
            return Ok(ApiResponse<AccountingSummaryDto>.Success(result));
        }

        [HttpGet("income")]
        public async Task<IActionResult> GetIncome([FromQuery] DateTime from, [FromQuery] DateTime to)
        {
            var result = await _service.GetIncomeAsync(from, to);
            return Ok(ApiResponse<IEnumerable<IncomeEntryDto>>.Success(result));
        }

        [HttpGet("expenses")]
        public async Task<IActionResult> GetExpenses([FromQuery] DateTime from, [FromQuery] DateTime to)
        {
            var result = await _service.GetExpensesAsync(from, to);
            return Ok(ApiResponse<IEnumerable<ExpenseEntryDto>>.Success(result));
        }
    }
}

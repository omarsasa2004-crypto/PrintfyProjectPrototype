using ElRehabPrinting.API.DTOs.Accounting;

namespace ElRehabPrinting.API.Services.Interfaces
{
    public interface IAccountingService
    {
        Task<AccountingSummaryDto> GetSummaryAsync(DateTime from,DateTime to);
        Task<IEnumerable<IncomeEntryDto>> GetIncomeAsync(DateTime from,DateTime to);
        Task<IEnumerable<ExpenseEntryDto>> GetExpensesAsync(DateTime from,DateTime to);

    }
}

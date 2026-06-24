using AutoMapper;
using ElRehabPrinting.API.DTOs.Accounting;
using ElRehabPrinting.API.Repostitories.Interfaces;
using ElRehabPrinting.API.Services.Interfaces;

namespace ElRehabPrinting.API.Services.Implementations
{
    public class AccountingService : IAccountingService
    {
        private readonly IPaymentRepository _paymentRepo;
        private readonly IPurchaseRepository _purchaseRepo;
        private readonly IMapper _mapper;

        public AccountingService(IPaymentRepository paymentRepo,
            IPurchaseRepository purchaseRepo, IMapper mapper)
        {
            _paymentRepo  = paymentRepo;
            _purchaseRepo = purchaseRepo;
            _mapper       = mapper;
        }

        public async Task<AccountingSummaryDto> GetSummaryAsync(DateTime from, DateTime to)
        {
            var income   = await GetIncomeAsync(from, to);
            var expenses = await GetExpensesAsync(from, to);

            var totalIncome   = income.Sum(i => i.Amount);
            var totalExpenses = expenses.Sum(e => e.TotalCost);

            return new AccountingSummaryDto
            {
                PeriodFrom    = from,
                PeriodTo      = to,
                TotalIncome   = totalIncome,
                TotalExpenses = totalExpenses,
                NetProfit     = totalIncome - totalExpenses,
            };
        }

        public async Task<IEnumerable<IncomeEntryDto>> GetIncomeAsync(DateTime from, DateTime to)
        {
            var payments = await _paymentRepo.GetByStatusAsync("PAID");
            return _mapper.Map<IEnumerable<IncomeEntryDto>>(
                payments.Where(p =>
                    
                    p.Paid_At >= from &&
                    p.Paid_At <= to));
        }

        public async Task<IEnumerable<ExpenseEntryDto>> GetExpensesAsync(DateTime from, DateTime to)
        {
            var purchases = await _purchaseRepo.GetAllAsync();
            return _mapper.Map<IEnumerable<ExpenseEntryDto>>(
                purchases.Where(p =>
                    p.Purchased_Date >= from &&
                    p.Purchased_Date <= to));
        }
    }
}

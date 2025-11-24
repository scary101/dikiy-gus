using gus_API.Models;
using gus_API.Models.DTOs.WalletDTOs;
using Microsoft.EntityFrameworkCore;

namespace gus_API.Service
{
    public class WalletService
    {
        private readonly AppDbContext _context;
        private readonly UserService _userService;

        public WalletService(AppDbContext context, UserService userService)
        {
            _context = context;
            _userService = userService;
        }

        public async Task AddAccrualsForCompletedOrderAsync(Order order)
        {
            if (order == null)
                throw new ArgumentNullException(nameof(order));

            var itemsByEntrepreneur = order.OrderItems
                .GroupBy(oi => oi.Product.EntrepreneurId);

            foreach (var group in itemsByEntrepreneur)
            {
                int entrepreneurId = group.Key;
                decimal totalForEntrepreneur = group.Sum(oi => oi.Price * oi.Quantity);
                decimal commission = totalForEntrepreneur * 0.1m; 
                decimal payout = totalForEntrepreneur - commission;

                var wallet = await _context.Wallets
                    .Include(w => w.Accruals)
                    .FirstOrDefaultAsync(w => w.EntrepreneurId == entrepreneurId);

                if (wallet == null)
                    throw new InvalidOperationException($"Кошелек предпринимателя {entrepreneurId} не найден");

                var accrual = new Accrual
                {
                    WalletId = wallet.Id,
                    OrderId = order.Id,
                    Amount = totalForEntrepreneur,
                    Commission = commission,
                    Payout = payout
                };

                _context.Accruals.Add(accrual);

                wallet.Balance = (wallet.Balance ?? 0) + payout;
            }

            await _context.SaveChangesAsync();
        }

        public async Task<WalletDto> GetWalletBalanceAsync()
        {
            var user = await _userService.GetCurrentEntrepreneurAsync();
            if (user == null) throw new InvalidOperationException("Пользователь не авторизован");

            var wallet = await _context.Wallets
                .FirstOrDefaultAsync(w => w.EntrepreneurId == user.Id);

            if (wallet == null) throw new InvalidOperationException("Кошелек не найден");

            return new WalletDto
            {
                Balance = wallet.Balance ?? 0
            };
        }

        public async Task<List<AccrualDto>> GetWalletTransactionsAsync(DateTime? dateFrom = null, DateTime? dateTo = null)
        {
            var user = await _userService.GetCurrentEntrepreneurAsync();
            if (user == null) throw new InvalidOperationException("Пользователь не авторизован");

            var wallet = await _context.Wallets
                .Include(w => w.Accruals)
                    .ThenInclude(a => a.Order)
                .FirstOrDefaultAsync(w => w.EntrepreneurId == user.Id);

            if (wallet == null) throw new InvalidOperationException("Кошелек не найден");

            var accruals = wallet.Accruals.AsQueryable();

            if (dateFrom.HasValue)
                accruals = accruals.Where(a => a.Order != null && a.Order.CreatedAt >= dateFrom.Value);

            if (dateTo.HasValue)
                accruals = accruals.Where(a => a.Order != null && a.Order.CreatedAt <= dateTo.Value);
            var debug = wallet.Accruals.ToList();
            return accruals
                .Select(a => new AccrualDto
                {
                    Id = a.Id,
                    OrderId = a.OrderId ?? 0,
                    Amount = a.Amount,
                    Commission = a.Commission ?? 0,
                    Payout = a.Payout ?? 0,
                    CreatedAt = (DateTime)a.Order.CreatedAt
                })
                .OrderByDescending(a => a.CreatedAt)
                .ToList();
        }



    }
}

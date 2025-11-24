using gus_API.Service;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;


[Route("api/[controller]")]
[ApiController]

public class WalletController : ControllerBase
{
    private readonly WalletService _walletService;

    public WalletController(WalletService walletService)
    {
        _walletService = walletService;
    }

    [HttpGet("balance")]
    public async Task<IActionResult> GetBalance()
    {
        var balance = await _walletService.GetWalletBalanceAsync();
        return Ok(balance);
    }

    [HttpGet("transactions")]
    public async Task<IActionResult> GetTransactions([FromQuery] DateTime? dateFrom, [FromQuery] DateTime? dateTo)
    {
        var transactions = await _walletService.GetWalletTransactionsAsync(dateFrom, dateTo);
        return Ok(transactions);
    }

}

using BankServer.DTOS;
using BankServer.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace BankServer.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TransactionController : ControllerBase
    {
        private readonly ITransactionService _transactionService;

        public TransactionController(ITransactionService transactionService)
        {
            _transactionService = transactionService;
        }

        [HttpPost("deposit")]
        public IActionResult Deposit(DepositDTO dTO)
        {
            _transactionService.Deposit(dTO);
            return Ok();
        }
        [HttpPost("withdraw")]
        public IActionResult Withdraw(WithdrawDTO dTO)
        {
            _transactionService.Withdraw(dTO);
            return Ok();
        }
        [HttpPost("transfer")]
        public IActionResult Transfer(TransferDTO dTO)
        {
            _transactionService.Transfer(dTO);
            return Ok();
        }
    }
}

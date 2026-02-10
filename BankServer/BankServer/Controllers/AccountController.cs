using BankServer.DTOS;
using BankServer.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace BankServer.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AccountController : ControllerBase
    {
       private readonly IAccountService _accountService;
       private readonly TransactionService _transactionService;
        private AccountController(ITransactionService transactionService, IAccountService accountService)
        {
            _accountService = accountService;
            _transactionService = transactionService;
        }
        [HttpPost]
        public IActionResult CreateAccount(AccountDetailsDTO dTO)
        {
            _accountService.CreateAccount(dTO);
            return Ok();
        }

        [HttpGet("{accountNumber}/balance")]
        public IActionResult GetBalance(string accountNumber)
        {
            var balance = _accountService.GetBalance(accountNumber);
            return Ok(balance);
        }
        [HttpGet("{accountNumber}/transactions")]
        public IActionResult GetTransactions(string accountNumber)
        {
            var transactions = _transactionService.GetAccountTransactions(accountNumber);
            return Ok(transactions);
        }
        
    }
}

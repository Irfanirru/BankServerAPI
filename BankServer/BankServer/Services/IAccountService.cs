namespace BankServer.Services
{
    public interface IAccountService
    {
        Account GetAccountNumber(string accountnumber);
        void IncreaseBalance(string accountnumber, decimal amount);
        void DecreaseBalance(string accountnumber, decimal amount);
    }
}

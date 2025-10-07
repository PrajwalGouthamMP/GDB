using GDB.Business.Entities.Accounts;
using GDB.Business.Entities.Payees;
using GDB.Business.Entities.Transaction;

namespace GDB.Business.Services.Accounts
{
    public interface IAccountService
    {
        bool Close(string accountNumber);
        Account Open(Account account);

        Account Withdraw(WithdrawDTO withdrawDTO);

        Account Deposit(DepositDTO depositDTO);

        public List<Payee> GetPayees(string accountNumber);
        bool ValidateAccountNumber(string accountNumber);

        public bool Transfer(TransferDTO transferDTO);

      
    }
}
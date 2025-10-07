using GDB.Business.Entities.Accounts;
using GDB.Business.Entities.Payees;
using GDB.Business.Entities.Transaction;
using GDB.Business.Entities.Transaction;

namespace GDB.Repositories
{
    public interface IAccountRepository
    {
        bool CheckIfAccountIsAvailable(Account account);
        Account CheckIfAccountIsAvailable(int accountNumber);

   
        bool Close(int accountNumber);
        bool Open(Account account);

        bool Update(String accountNumber, double amount);

        List<Payee> GetAllPayees(string accountNumber);

        public List<TransferDTO> GetAllTranferLogs(string accountNumber, DateOnly date);
    }
}
using GDB.Business.Entities;
using System.Diagnostics.Contracts;

namespace Datastore
{
    public static class AccountTableInMemory
    {
        static List<Account> accounts = new List<Account>();

        public static List<Account> GetAllAccounts()
        {
            return accounts;
        }

        public static bool AddNewAccount(Account account)
        {
            accounts.Add(account);
            return true;
        }
    }
}

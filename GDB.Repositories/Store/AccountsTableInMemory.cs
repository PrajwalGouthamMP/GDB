using GDB.Business.Entities.Accounts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GDB.Repositories.Store
{
    internal static class AccountsTableInMemory
    {
        private static List<Account> accounts = new List<Account>();
        private static int accountId = 1000;

        public static List<Account> GetAccounts()
        {
            return accounts;
        }

        public static bool AddAccount(Account account)
        {
            accounts.Add(account);

            return true;
        }
        
        public static int GenerateAccountNumber()
        {
            return accountId++;
        }

    }
}

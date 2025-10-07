using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GDB.Business.Entities.Accounts;
using GDB.Business.Entities.Transaction;


namespace GDB.Business.Services.Accounts
{
    internal class AccountPrevilegManager
    {

        static Dictionary<(Privilege, AccountType), double> transferLimits = new Dictionary<(Privilege, AccountType), double>();

        static AccountPrevilegManager()
        {

            transferLimits[(Privilege.Premium, AccountType.Savings)] = 100000.0;
            transferLimits[(Privilege.Premium, AccountType.Current)] = 1000000.0;
            transferLimits[(Privilege.Gold, AccountType.Savings)] = 50000.0;
            transferLimits[(Privilege.Gold, AccountType.Current)] = 500000.0;
            transferLimits[(Privilege.Silver, AccountType.Savings)] = 25000.0;
            transferLimits[(Privilege.Silver, AccountType.Current)] = 250000.0;

        }

        public static double GetDailyTransferLimit(AccountType accountType,Privilege previlege)
        {
            return transferLimits[(previlege,accountType)];
        }
    }
}


using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GDB.Business.Services.Accounts
{
    public class AccountServiceFactory
    {
        #region Properties
        private static readonly IAccountService _accountService = new AccountService();
        #endregion

        #region Create
        /// <summary>
        /// creates interface object of IAccountService and returns the same
        /// </summary>
        /// <returns></returns>
        public static IAccountService Create()
        {
            return _accountService;
        }
        #endregion
    }
}

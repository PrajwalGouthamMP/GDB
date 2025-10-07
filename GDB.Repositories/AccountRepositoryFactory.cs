using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GDB.Repositories
{
    public class AccountRepositoryFactory
    {
        #region Properties
        private static readonly IAccountRepository _accountRepository = new AccountRepository();
        #endregion

        #region Create
        /// <summary>
        /// Creates the interface object and returns the same
        /// </summary>
        /// <returns></returns>
        public static IAccountRepository Create()
        {
            return _accountRepository;
        }
        #endregion
    }
}

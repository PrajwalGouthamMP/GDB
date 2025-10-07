using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GDB.Business.Entities.Transaction
{
    public class DepositDTO
    {
        #region Properties
        public string  AccountNumber { get; set; }
        public double AmountToDeposit { get; set; }
        #endregion

        #region Constructor

        /// <summary>
        /// <param name="accountNumber">
        /// <param name="accountNumber">
        /// </summary>
        public DepositDTO(string accountNumber,double amount)
        {
            AccountNumber = accountNumber;
            AmountToDeposit = amount;
        }
        #endregion

    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GDB.Business.Entities.Transaction
{
    public class WithdrawDTO
    {
        #region Properties
        public string AccountNumber { get; set; }
        public int PinNumber { get; set; }

        public double AmountToWithdraw { get; set; }
        #endregion

    }
}

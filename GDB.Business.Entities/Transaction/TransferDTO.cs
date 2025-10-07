using GDB.Business.Entities.Accounts;
using GDB.Business.Entities.Payees;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GDB.Business.Entities.Transaction
{
    public class TransferDTO
    {

        public string SenderAccount { get; set; }

        public Payee Payee{ get; set; }

        public double Amount { get; set; }

        public int PinNumber { get; set; }

        public TransferMode TransferMode { get; set; }
    }
}

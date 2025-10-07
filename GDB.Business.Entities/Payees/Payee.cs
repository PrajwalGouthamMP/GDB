using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GDB.Business.Entities.Payees
{
    public class Payee
    {
        public string PayeeName { get; set; }
        public string AccountNumber { get; set; }

        public string BankName { get; set; }

        public string IFSCCode { get; set; }
        public string Branch { get; set; }

        public DateTime ActivatedDate { get; set; }

        public DateTime InactivatedDate { get; set; }

        public PayeeStatus PayeeStatus { get; set; }

        public PayeeSource PayeeSource { get; set; }

        
    }
}

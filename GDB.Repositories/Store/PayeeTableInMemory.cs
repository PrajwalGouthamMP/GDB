using GDB.Business.Entities.Payees;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GDB.Repositories.Store
{
    internal class PayeeTableInMemory
    {
        public static List<Payee> Payees { get; set; }

        public static List<Payee> GetAllPayees()
        {
            Payees = new List<Payee>();
            Payees.Add(new Payee()
            {
                AccountNumber = "GDB1010",
                PayeeName = "Shravan Kumar",
                BankName = "GDB",
                IFSCCode = "GDB0045",
                Branch = "Bangalore",
                PayeeSource = PayeeSource.INTERNAL,
                PayeeStatus = PayeeStatus.ACTIVE,


            });
            Payees.Add(new Payee()
            {
                AccountNumber = "CNRB2020",
                PayeeName = "Pratheek Raj",
                BankName = "Canara Bank",
                IFSCCode = "GDB0045",
                Branch = "Shivamogga",
                PayeeSource = PayeeSource.EXTERNAL,
                PayeeStatus = PayeeStatus.ACTIVE,
            });

            Payees.Add(new Payee()
            {
                AccountNumber = "HDFC3030",
                PayeeName = "Ravi Bishnoi",
                BankName = "Axis Bank",
                IFSCCode = "AXS0135",
                Branch = "Punjab",
                PayeeSource = PayeeSource.EXTERNAL,
                PayeeStatus = PayeeStatus.INACTIVE,
            });

            return Payees;


        }
    }
}

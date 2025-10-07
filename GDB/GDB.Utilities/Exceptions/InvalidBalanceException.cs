using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GDB.Utilities.Exceptions
{
    public class InvalidBalanceException : Exception
    {
        public InvalidBalanceException()
        {

        }
        public InvalidBalanceException(string msg) : base(msg)
        {

        }

        public InvalidBalanceException(string msg, Exception exception) : base(msg, exception)
        {
           

        }
    }
}

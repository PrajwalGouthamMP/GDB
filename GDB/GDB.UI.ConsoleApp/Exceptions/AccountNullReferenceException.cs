using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GDB.Utilities.Exceptions
{
    public class AccountNullReferenceException : Exception
    {
        public AccountNullReferenceException()
        {

        }
        public AccountNullReferenceException(string msg) : base(msg)
        {

        }

        public AccountNullReferenceException(string msg, Exception exception) : base(msg, exception)
        {


        }
    }
}
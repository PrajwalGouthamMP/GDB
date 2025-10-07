using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GDB.Utilities.Exceptions
{
    public class InvalidPhoneNumberException: Exception
    {
        public InvalidPhoneNumberException()
        {

        }
        public InvalidPhoneNumberException(string msg) : base(msg)
        {

        }

        public InvalidPhoneNumberException(string msg, Exception exception) : base(msg, exception)
        {
           

        }
    }
}

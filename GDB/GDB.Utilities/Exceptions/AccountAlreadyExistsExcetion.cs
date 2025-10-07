using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GDB.Utilities.Exceptions
{
    public class AccountAlreadtExistsException : Exception
    {
        public AccountAlreadtExistsException()
        {

        }
        public AccountAlreadtExistsException(string msg) : base(msg)
        {

        }

        public AccountAlreadtExistsException(string msg, Exception exception) : base(msg, exception)
        {


        }


    }
}

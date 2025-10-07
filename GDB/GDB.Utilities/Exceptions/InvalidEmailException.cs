using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GDB.Utilities.Exceptions
{
    public class InvalidEmailException : Exception
    {
        public InvalidEmailException()
        {

        }
        public InvalidEmailException(string msg) : base(msg)
        {

        }

        public InvalidEmailException(string msg, Exception exception) : base(msg, exception)
        {
           

        }
    }
}

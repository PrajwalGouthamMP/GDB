using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GDB.Utilities.Exceptions
{
    public class InvalidPinNumberException : Exception
    {
        public InvalidPinNumberException() { 

        }
        public InvalidPinNumberException(string msg) : base(msg)
        {

        }

        public InvalidPinNumberException(string msg, Exception exception) : base(msg, exception)
        {
           

        }
    }
}

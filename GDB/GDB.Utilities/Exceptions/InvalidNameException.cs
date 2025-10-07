using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GDB.Utilities.Exceptions
{
    public class InvalidNameException : Exception
    {
        public InvalidNameException()
        {

        }
        public InvalidNameException(string msg) : base(msg)
        {

        }

        public InvalidNameException(string msg, Exception exception) : base(msg, exception)
        {
           

        }
    }
}

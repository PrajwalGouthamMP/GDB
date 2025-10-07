using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GDB.Utilities.Exceptions
{
    public class InvalidAadharException : Exception
    {
        public InvalidAadharException()
        {

        }
        public InvalidAadharException(string msg) : base(msg)
        {

        }

        public InvalidAadharException(string msg, Exception exception) : base(msg, exception)
        {


        }


    }
}

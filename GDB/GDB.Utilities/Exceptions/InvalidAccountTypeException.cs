using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GDB.Utilities.Exceptions
{
    public class InvalidAccountTypeException : Exception
    {
        public InvalidAccountTypeException()
        {

        }
        public InvalidAccountTypeException(string msg) : base(msg)
        {

        }

        public InvalidAccountTypeException(string msg, Exception exception) : base(msg, exception)
        {


        }
    }
}
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GDB.Utilities.Exceptions
{
    public class InvalidDateOfBirthException : Exception
    {
        public InvalidDateOfBirthException()
        {

        }
        public InvalidDateOfBirthException(string msg) : base(msg)
        {

        }

        public InvalidDateOfBirthException(string msg, Exception exception) : base(msg, exception)
        {


        }


    }
}

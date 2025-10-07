using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GDB.Utilities.Exceptions
{
    public class InvalidGenderException : Exception
    {
        public InvalidGenderException()
        {

        }
        public InvalidGenderException(string msg) : base(msg)
        {

        }

        public InvalidGenderException(string msg, Exception exception) : base(msg, exception)
        {
           

        }
    }
}

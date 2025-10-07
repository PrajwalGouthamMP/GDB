using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GDB.Utilities.Exceptions
{
    public class InvalidCompanyRegistrationNumberException : Exception
    {
        public InvalidCompanyRegistrationNumberException()
        {

        }
        public InvalidCompanyRegistrationNumberException(string msg) : base(msg)
        {

        }

        public InvalidCompanyRegistrationNumberException(string msg, Exception exception) : base(msg, exception)
        {
           

        }
    }
}

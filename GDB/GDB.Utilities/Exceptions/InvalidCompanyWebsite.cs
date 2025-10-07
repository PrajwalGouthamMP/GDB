using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GDB.Utilities.Exceptions
{
    public class InvalidCompanyWebsiteException : Exception
    {
        public InvalidCompanyWebsiteException()
        {

        }
        public InvalidCompanyWebsiteException(string msg) : base(msg)
        {

        }

        public InvalidCompanyWebsiteException(string msg, Exception exception) : base(msg, exception)
        {
           

        }
    }
}

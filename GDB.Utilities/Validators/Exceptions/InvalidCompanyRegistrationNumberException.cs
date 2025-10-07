using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GDB.Utilities.Validators.Exceptions
{
    #region constructor
    public class InvalidCompanyRegistrationNumberException : ApplicationException
    {
        public InvalidCompanyRegistrationNumberException() { }
        public InvalidCompanyRegistrationNumberException(string message) : base(message)
        {

        }
        public InvalidCompanyRegistrationNumberException(string? message, Exception? innerException) : base(message, innerException)
        {

        }
        #endregion

    }
}

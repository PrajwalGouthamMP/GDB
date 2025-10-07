using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GDB.Utilities.Validators.Exceptions
{
    #region constructor
    public class InvalidPhoneNumberException : ApplicationException
    {
        public InvalidPhoneNumberException() { }
        public InvalidPhoneNumberException(string message) : base(message)
        {

        }
        public InvalidPhoneNumberException(string? message, Exception? innerException) : base(message, innerException)
        {

        }
        #endregion

    }
}

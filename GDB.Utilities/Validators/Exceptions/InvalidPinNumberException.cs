using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GDB.Utilities.Validators.Exceptions
{
    #region constructor
    public class InvalidPinNumberException : ApplicationException
    {
        public InvalidPinNumberException() { }
        public InvalidPinNumberException(string message) : base(message)
        {

        }
        public InvalidPinNumberException(string? message, Exception? innerException) : base(message, innerException)
        {

        }
        #endregion

    }
}

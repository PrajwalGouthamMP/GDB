using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GDB.Utilities.Validators.Exceptions
{
    public class InvalidAadharNumberException : ApplicationException
    {
        #region constructor
        public InvalidAadharNumberException() { }
        public InvalidAadharNumberException(string message) : base(message)
        {

        }
        public InvalidAadharNumberException(string? message, Exception? innerException) : base(message, innerException)
        {

        }
        #endregion
    }
}

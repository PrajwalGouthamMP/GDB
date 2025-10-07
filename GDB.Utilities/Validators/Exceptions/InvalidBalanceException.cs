using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GDB.Utilities.Validators.Exceptions
{
    #region constructor
    public class InvalidBalanceException : ApplicationException
    {
        public InvalidBalanceException() { }
        public InvalidBalanceException(string message) : base(message)
        {

        }
        public InvalidBalanceException(string? message, Exception? innerException) : base(message, innerException)
        {

        }
        #endregion
    }
}

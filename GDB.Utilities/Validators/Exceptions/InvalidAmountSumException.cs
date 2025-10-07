using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GDB.Utilities.Validators.Exceptions
{
    #region constructor
    public class InvalidAmountSumException : ApplicationException
    {
        public InvalidAmountSumException() { }
        public InvalidAmountSumException(string message) : base(message)
        {

        }
        public InvalidAmountSumException(string? message, Exception? innerException) : base(message, innerException)
        {

        }
        #endregion
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GDB.Utilities.Validators.Exceptions
{
    #region constructor
    public class InvalidEmailException : ApplicationException
    {
        public InvalidEmailException() { }
        public InvalidEmailException(string message) : base(message)
        {

        }
        public InvalidEmailException(string? message, Exception? innerException) : base(message, innerException)
        {

        }
        #endregion

    }
}

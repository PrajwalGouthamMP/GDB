using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GDB.Utilities.Validators.Exceptions
{
    #region constructor
    public class InvalidGenderException : ApplicationException
    {
        public InvalidGenderException() { }
        public InvalidGenderException(string message) : base(message)
        {

        }
        public InvalidGenderException(string? message, Exception? innerException) : base(message, innerException)
        {

        }
        #endregion

    }
}

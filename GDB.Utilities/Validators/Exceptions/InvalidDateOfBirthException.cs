using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GDB.Utilities.Validators.Exceptions
{
    #region constructor
    public class InvalidDateOfBirthException : ApplicationException
    {
        public InvalidDateOfBirthException() { }
        public InvalidDateOfBirthException(string message) : base(message)
        {

        }
        public InvalidDateOfBirthException(string? message, Exception? innerException) : base(message, innerException)
        {

        }
        #endregion

    }
}

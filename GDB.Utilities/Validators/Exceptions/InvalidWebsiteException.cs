using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GDB.Utilities.Validators.Exceptions
{
    public class InvalidWebsiteException : ApplicationException
    {
        #region constructor
        public InvalidWebsiteException() { }
        public InvalidWebsiteException(string message) : base(message)
        {

        }
        public InvalidWebsiteException(string? message, Exception? innerException) : base(message, innerException)
        {

        }
        #endregion
    }
}

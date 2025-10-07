using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GDB.UI.ConsoleApp.Exceptions
{
    public class AccountNullException: ApplicationException
    {
        #region Constructor
        public AccountNullException() { }
        public AccountNullException(string message) : base(message)
        {

        }
        public AccountNullException(string? message, Exception? innerException) : base(message, innerException)
        {

        }
        #endregion
    }
}

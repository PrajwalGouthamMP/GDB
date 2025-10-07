using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GDB.Utilities.Validators.Exceptions
{
    #region constructor
    public class InvalidNameException: ApplicationException
    {
        public InvalidNameException() { }
        public InvalidNameException(string message) : base(message)
        {

        }
        public InvalidNameException(string? message, Exception? innerException): base(message, innerException)
        {
            
        }
        #endregion

    }
}

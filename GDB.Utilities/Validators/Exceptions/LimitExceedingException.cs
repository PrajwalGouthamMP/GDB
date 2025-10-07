using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GDB.Utilities.Validators.Exceptions
{
    public class LimitExceedingException:Exception
    {
        public LimitExceedingException()
        {
        }

        public LimitExceedingException(string? message) : base(message)
        {
        }

        public LimitExceedingException(string? message, Exception? innerException) : base(message, innerException)
        {

        }
    }
}

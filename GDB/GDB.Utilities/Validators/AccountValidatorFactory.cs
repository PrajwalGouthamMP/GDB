using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GDB.Utilities.Validators
{
    public class AccountValidatorFactory
    {

       public static IAccountValidator GetSavingsValidator()
        {
            return new SavingsValidator();
        }

        public static IAccountValidator GetCurrentValidator()
        {
            return new CurrentValidator();
        }
    }
}

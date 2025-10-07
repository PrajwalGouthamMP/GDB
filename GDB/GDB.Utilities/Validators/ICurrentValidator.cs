using GDB.Utilities.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace GDB.Utilities.Validators
{
    public interface ICurrentValidator
    {
        public bool IsCompanyRegistrationNumberValid(string regNumber);

        public bool isWebSiteValid(string website);
        
    }
}

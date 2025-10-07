using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata.Ecma335;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using GDB.Utilities.Exceptions;

namespace GDB.Utilities.Validators
{
    public class CurrentValidator:AccountValidator,ICurrentValidator
    {
        public bool IsCompanyRegistrationNumberValid(string regNumber)
        {
            if (regNumber.Length != 8 || !Regex.IsMatch(regNumber, @"^[a-zA-Z0-9]{8}$"))
            {
                throw new InvalidCompanyRegistrationNumberException(" Registration Number must contain only 8 characters wither letters or numbers.");
                
            }
            return true;
        }
        public bool isWebSiteValid(string website)
        {
            if (!Uri.IsWellFormedUriString(website, UriKind.Absolute))
            {
                throw new InvalidCompanyWebsiteException(" Invalid website URL.");
                
            }
            return true;
        }

    }
}

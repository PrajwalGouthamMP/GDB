using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;


namespace GDB.Utilities.Validators
{
    public class CurrentValidator : AccountValidator, ICurrentValidator
    {
        #region IsCompanyRegistrationNumberValid
        /// <summary>
        /// Validate sthe company registration number is in specified format
        /// </summary>
        /// <param name="companyRegistrationNumber"></param>
        /// <returns></returns>
        /// <exception cref="Exceptions.InvalidCompanyRegistrationNumberException"></exception>
        public bool IsCompanyRegistrationNumberValid(string companyRegistrationNumber)
        {
            bool isValid = false;
            companyRegistrationNumber = companyRegistrationNumber.Trim().ToLower();

            if (companyRegistrationNumber.Length != 8 && !Regex.IsMatch(companyRegistrationNumber, @"^[0-9A-Za-z]{8}$"))
            {
                throw new Exceptions.InvalidCompanyRegistrationNumberException("Invalid Company Registration Number\nThe registration number should be 8 characters long\nThe registration number can contain characters or numbers");
            }
            else
                isValid = true;
            return isValid;
        }
        #endregion

        #region IsWebsiteValid
        /// <summary>
        /// Validates the website url is valid
        /// </summary>
        /// <param name="website"></param>
        /// <returns></returns>
        /// <exception cref="Exceptions.InvalidWebsiteException"></exception>
        public bool IsWebsiteValid(string website)
        {
            bool isValid = false;
            website = website.Trim().ToLower();

            if (!Uri.IsWellFormedUriString(website, UriKind.Absolute) && !string.IsNullOrEmpty(website))
            {
                throw new Exceptions.InvalidWebsiteException("Website should either be empty or be a fully qualified domain name");
            }
            else
                isValid = true;
            return isValid;
        }
        #endregion

    }
}

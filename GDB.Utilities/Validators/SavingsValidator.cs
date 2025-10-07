using GDB.Utilities.Validators.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace GDB.Utilities.Validators
{
    public class SavingsValidator : AccountValidator, ISavingsValidator
    {
        #region IsDateOfBirthValid
        /// <summary>
        /// Validates date of birth is not in future
        /// </summary>
        /// <param name="dateOfBirth"></param>
        /// <returns></returns>
        /// <exception cref="InvalidDateOfBirthException"></exception>
        public bool IsDateOfBirthValid(DateTime dateOfBirth)
        {
            bool isValid = false;

            if (dateOfBirth > DateTime.Now)
            {
                throw new InvalidDateOfBirthException("Invalid Date Of Birth\n Date of birth cannot be in the future \n date of birth should be in the specified format");
            }
            else
                isValid = true;

            return isValid;
        }
        #endregion

        #region IsGenderValid
        /// <summary>
        /// Ensures the gender is male femle or others
        /// </summary>
        /// <param name="gender"></param>
        /// <returns></returns>
        /// <exception cref="InvalidGenderException"></exception>
        public bool IsGenderValid(string gender)
        {
            bool isValid = false;

            if (!gender.Equals("Male", StringComparison.OrdinalIgnoreCase) && !gender.Equals("Female", StringComparison.OrdinalIgnoreCase) && !gender.Equals("Other", StringComparison.OrdinalIgnoreCase))
            {
                throw new InvalidGenderException("Invalid Gender\nEnter Male or Female or Other");
            }
            else
                isValid = true;

            return isValid;
        }
        #endregion

        #region IsAadharNumberValid
        /// <summary>
        /// Validates the aadhar number is in specified format
        /// </summary>
        /// <param name="aadharNumber"></param>
        /// <returns></returns>
        /// <exception cref="InvalidAadharNumberException"></exception>
        public bool IsAadharNumberValid(string aadharNumber)
        {
            bool isValid = false;

            if (aadharNumber.Trim().Length != 12 && !Regex.IsMatch(aadharNumber, @"^[2-9][0-9]{3}[0-9]{4}[0-9]{4}$"))
            {
                throw new InvalidAadharNumberException("Invalid Aadhar Number. Should be 12 numbers\nAadhar Number should not start with 0 or 1");
            }
            else
                isValid = true;

            return isValid;
        }
        #endregion
    }
}

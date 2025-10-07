using GDB.Utilities.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Headers;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace GDB.Utilities.Validators
{
    public class SavingsValidator : AccountValidator, ISavingsValidator
    {
        public bool IsDateOfBirthValid(DateTime dateOfBirth)
        {
         
            if (dateOfBirth > DateTime.Now)
            {
                throw new InvalidDateOfBirthException(" Date of birth cannot be greater than current date.");

            }
            return true;
        }
        public bool IsGenderValid(string gender)
        {

            if (!string.Equals(gender, "Male", StringComparison.OrdinalIgnoreCase) &&
                !string.Equals(gender, "Female", StringComparison.OrdinalIgnoreCase) &&
                !string.Equals(gender, "Prefer not to say", StringComparison.OrdinalIgnoreCase))
            {
                throw new InvalidGenderException("❌ Invalid input. Please enter either 'Male', 'Female', or 'Prefer not to say'.");


            }
            return true;
        }

        public bool IsAadharNumberValid(string aadhar)
        {
            if (!Regex.IsMatch(aadhar, @"^\d{12}$"))
            {
                throw new InvalidAadharException("❌ Aadhar number must be 12 digits.");

            }
            return true;
        }

    }
}

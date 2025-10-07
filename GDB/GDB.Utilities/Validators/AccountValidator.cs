using GDB.Utilities.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace GDB.Utilities.Validators
{
    public abstract class AccountValidator: IAccountValidator
    {
       public bool IsNameValid(string name)  {
            bool valid = true;

            if (string.IsNullOrWhiteSpace(name))
            {
                throw new InvalidNameException(" Name cannot be null or empty");
                
            }

            if (name.Length <= 2)
            {
 
                throw new InvalidNameException("Name must be more than 2 characters");
            }

            if (!Regex.IsMatch(name, @"^[a-zA-Z\s'.,]+$"))
            {
    
                throw new InvalidNameException(" Name can only contain letters, spaces, and (' , .).");

            }
            return valid;
        }
        public bool IsEmailValid(string email) {
            if (!Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            {
                throw new InvalidEmailException("Invalid Email Adress");
               
            }
            return true;
        }

        public bool IsPhoneNumberValid(string phone) {
            if (!Regex.IsMatch(phone, @"^\d{10}$"))
            {
                throw new InvalidPhoneNumberException(" Phone number must be a 10-digit positive number.");
               
            }
            return true;
        }

        public bool IsPinNumberValid(string pinNumber) {
            if (!Regex.IsMatch(pinNumber, @"^\d{6}$"))
            {
                throw new InvalidPinNumberException(" Pin Number must be a 6-digit positive number.");

            }

            return true;

        }

        public bool IsBalanceValid(double balance) 
        {

            if (balance < 0)
            {
                throw new InvalidBalanceException(" Balance cannot be negative.");
           
            }
            return true;

        }



    }
}

using GDB.Utilities.Validators.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using GDB.Business.Entities.Accounts;

namespace GDB.Utilities.Validators
{
    public abstract class AccountValidator : IAccountValidator
    {
        #region IsNameValid
        /// <summary>
        /// Validates name format. Ensures no special character present 
        /// </summary>
        /// <param name="name"></param>
        /// <returns></returns>
        /// <exception cref="InvalidNameException"></exception>
        public bool IsNameValid(string name)
        {
            bool isValid = false;

            string trimmedName = name.Trim();

            if (string.IsNullOrEmpty(trimmedName) || trimmedName.Length < 2 || !Regex.IsMatch(trimmedName, @"^[a-zA-Z\s\.]+$"))
            {
                throw new InvalidNameException("Invalid name. Must be at least 2 characters and contain only letters, spaces, or periods.");
            }
            else
                isValid = true;

            return isValid;
        }
        #endregion

        #region IsPhoneNumberValid
        /// <summary>
        /// Ensures phone number is valid
        /// </summary>
        /// <param name="phoneNumber"></param>
        /// <returns></returns>
        /// <exception cref="InvalidPhoneNumberException"></exception>

        public bool IsPhoneNumberValid(string phoneNumber)
        {
            bool isValid = false;

            string trimmedPhoneNumber = phoneNumber.Trim();

            if (string.IsNullOrEmpty(trimmedPhoneNumber) || trimmedPhoneNumber.Length < 10 || !(Regex.IsMatch(trimmedPhoneNumber, @"^\d{10}$")))
            {
                throw new InvalidPhoneNumberException("Invalid Phone Number. Should be 10 numbers.");
            }
            else
                isValid = true;

            return isValid;
        }
        #endregion

        #region IsEmailValid
        /// <summary>
        /// validates email is in specified format
        /// </summary>
        /// <param name="email"></param>
        /// <returns></returns>
        /// <exception cref="InvalidEmailException"></exception>
        public bool IsEmailValid(string email)
        {
            bool isValid = false;

            string trimmedEmail = email.Trim();

            if (string.IsNullOrEmpty(trimmedEmail) || !(Regex.IsMatch(trimmedEmail, @"^[^@\s]+@[^@\s]+\.[^@\s]+$")))
            {
                throw new InvalidEmailException("Invalid Email\n Email should follow : abc@xyz.jkl format");
            }
            else
                isValid = true;

            return isValid;
        }
        #endregion

        #region IsPinNumberValid
        /// <summary>
        /// Validates the pin number is 6 digit integer
        /// </summary>
        /// <param name="pinNumber"></param>
        /// <returns></returns>
        /// <exception cref="InvalidPinNumberException"></exception>
        public bool IsPinNumberValid(int pinNumber)
        {
            bool isValid = false;

            if (pinNumber < 100000 || pinNumber > 999999){
                throw new InvalidPinNumberException("Invalid Pin Number. Should be 6 numbers.");
            }
            else
                isValid = true;

            return isValid;
        }
        #endregion

        #region IsAmountValid
        /// <summary>
        /// Validates the pin number is 6 digit integer
        /// </summary>
        /// <param name="pinNumber"></param>
        /// <returns></returns>
        /// <exception cref="InvalidAmountSumException"></exception>
        public bool IsAmountValid(double amount)
        {
            if (amount < 0)
                 throw new InvalidAmountSumException("Amount value cannot be negative");

                return true;
        }
        #endregion

        #region IsOpeningBalanceValid
        /// <summary>
        /// Ensures correct opening balance is maintained
        /// </summary>
        /// <param name="balance"></param>
        /// <param name="accountType"></param>
        /// <returns></returns>
        /// <exception cref="InvalidBalanceException"></exception>
        public bool IsOpeningBalanceValid(double balance, AccountType accountType)
        {
            bool isValid = false;

            if (balance < 0.0)
            {
                throw new InvalidBalanceException("Invalid Balance. Should be atleat 1000.00.");
            }
            else if(accountType.Equals(AccountType.Savings) && balance < 1000.00)
            {
                throw new InvalidBalanceException("Invalid Balance. Should be atleat 1000.00 for Savings Account.");
            }
            else if (accountType.Equals(AccountType.Current) && balance < 10000.00)
            {
                throw new InvalidBalanceException("Invalid Balance. Should be atleat 10000.00 for Current Account.");
            }
            else
                isValid = true;

            return isValid;
        }
        #endregion

    }
}

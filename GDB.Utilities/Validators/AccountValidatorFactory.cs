using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GDB.Business.Entities.Accounts;
namespace GDB.Utilities.Validators
{
    public class AccountValidatorFactory
    {
        #region Comments
        //Modify the factory to take in the accountType variable to create and return the current or savings account based on the need
        //This I think might be required to implement the factory -> A ICurrentValidator interface that implements the IAccountInterface
        //-> Making the factory take input of accountType => implement a if condition to check if the accountType is Current or Savings and return the respective interface to the AcceptAccountInfo
        //public static ISavingsValidator GetValidator()
        //{
        //    return new SavingsValidator();
        //}
        #endregion

        #region Getvalidator
        /// <summary>
        /// Creates the Interface object based on the account type provided
        /// </summary>
        /// <param name="accountType"></param>
        /// <returns></returns>
        /// <exception cref="Exceptions.InvalidAccountTypeException"></exception>
        public static IAccountValidator GetValidator(AccountType accountType)
        {
            if (accountType == AccountType.Savings)
            {
                return new SavingsValidator();
            }
            else if (accountType == AccountType.Current)
            {
                return new CurrentValidator();
            }
            else
            {
                throw new Exceptions.InvalidAccountTypeException("The account type is invalid");
            }
        }
        #endregion
    }
}

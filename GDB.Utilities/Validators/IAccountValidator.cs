using GDB.Utilities.Validators.Exceptions;
using GDB.Business.Entities.Accounts;

namespace GDB.Utilities.Validators
{
    public interface IAccountValidator
    {
        #region Properties
        bool IsOpeningBalanceValid(double balance, AccountType accountType);
        bool IsEmailValid(string email);
        bool IsNameValid(string name);
        bool IsPhoneNumberValid(string phoneNumber);
        bool IsPinNumberValid(int pinNumber);

        public bool IsAmountValid(double amount);
        #endregion
    }
}
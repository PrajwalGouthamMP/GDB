using GDB.Business.Entities;
using GDB.Repositories;
using GDB.Utilities;
using GDB.Utilities.Exceptions;
using System.Net.Http.Headers;
namespace GDB.Business.Services
{
    public class AccountServices
    {

        public static void ValidateSavingsData(Savings savings)
        {

        }

        public static void ValidateCurrentData(Current current)
        {

        }
        public static  void ValidateAccountData(Account account)
        {
            if(account is Savings)
                ValidateSavingsData((Savings)account);
            else if(account is Current)
                ValidateCurrentData((Current)account);   

        }
          //  IsAgeValid()


        public  Account Open(Account account) {
            Account updatedAccount = null;

            AccountRepository accountRepository = new AccountRepository();

            // Receive the account infomation


            // Validate the business and data logic
            ValidateAccountData(account);

            // Check if this account exists in DB
            if (accountRepository.CheckIfAccountIsAvailaible(account))
                throw new AccountAlreadtExistsException("Already you have an account with us..please Login to continue");

            // Call APIs to validate Aadhar // Company Registration Number


            // Call Repo and store in DB
            updatedAccount = accountRepository.Open(account);

            // Activate the account only if are ble to store data in DB

            //Return updated Account Object
            return updatedAccount;



        }
    }
}

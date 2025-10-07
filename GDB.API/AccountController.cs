using GDB.Business.Entities.Accounts;
using GDB.Business.Entities.Transaction;
using GDB.Business.Services.Accounts;
using GDB.Business.Entities.Payees;

namespace GDB.API
{
    public class AccountController
    {
        #region Properties
        private IAccountService accountService = null;
        #endregion

        #region Constructor
        public AccountController()
        {
            accountService = AccountServiceFactory.Create();
        }
        #endregion

        #region Core Functionalities
        /// <summary>
        /// Pass on the object recieved from UI to Business logic to create the account
        /// </summary>
        /// <param name="account"></param>
        /// <returns>Updated Account</returns>
        public Account Open(Account account)
        {
            Account accountUpdated = null;

            //Recieve the information - Above account is received as parameter
            //Valdiate the request from the ui

            //Call the business logic to perform the next steps
            //Receive the information sent from business
            accountUpdated = accountService.Open(account);


            //Send to UI
            return accountUpdated;
        }


        /// <summary>
        /// Pass on the information recieved from UI to business layer to close the account
        /// </summary>
        /// <param name="accountNumber"></param>
        /// <returns>Updated Account</returns>
        public bool Close(string accountNumber)
        {
            // recieve the account number
            //call business logic
            bool result = accountService.Close(accountNumber);

            return result;
        }


        /// <summary>
        /// Pass on the information recieved from UI to business layer to Withdraw from the account
        /// </summary>
        /// <param name="winthdrawDTO"></param>
        /// <returns>Updated Account</returns>
        public Account Withdraw(WithdrawDTO winthdrawDTO)
        {
            return accountService.Withdraw(winthdrawDTO);
        }


        /// <summary>
        /// Pass on the information recieved from UI to business layer to Deposit to the account
        /// </summary>
        /// <param name="depositDTO"></param>
        /// <returns>Updated Account</returns>
        public Account Deposit(DepositDTO depositDTO)
        {
            return accountService.Deposit(depositDTO);
        }

        public bool Transfer(TransferDTO transferDTO)
        {
            return accountService.Transfer(transferDTO);
        }


        public List<Payee> GetPayees(string accountNumber)
        {
            return accountService.GetPayees(accountNumber);
        }
        #endregion

    }
}

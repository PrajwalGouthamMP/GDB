using GDB.Business.Entities;
using GDB.Business.Services;

namespace GDB.API
{
    public class AccountsControler
    {
        public Account Open(Account account)
        {
            Account? accountUpdated= null; 
            // Receive the information
      
            // Validate the request from UI
            // Username and Password Checking

            // Call the business logic to Perform the next steps
            if (account is Savings || account is Current)
            {
                AccountServices accountServices = new AccountServices();
                 accountUpdated = accountServices.Open(account);
            }
            //Receive the information sent from business

            //Send Back to UI
            return accountUpdated;


        }
    }
}

using Datastore;
using GDB.Business.Entities;


namespace GDB.Repositories
{
    public class AccountRepository
    {
         
   
        public bool CheckIfAccountIsAvailaible(Account account)
        {
            List<Account> accounts = AccountTableInMemory.GetAllAccounts();
            foreach (Account storedAccount in accounts)
            {
                // Check if both are Savings
                if (account is Savings accSavings && storedAccount is Savings storedSavings)
                {
                    if (accSavings.AadharNumber == storedSavings.AadharNumber)
                    {
                        return true;
                    }
                }
                // Check if both are Current
                else if (account is Current accCurrent && storedAccount is Current storedCurrent)
                {
                    if (accCurrent.RegistrationNumber == storedCurrent.RegistrationNumber)
                    {
                        return true;
                    }
                }
            }

            return false;

        }

        public Account Open(Account account) {
            string accountNumber = "123456";
            bool isActive = true;
            DateTime activatedDateTime=DateTime.Now;

            account.ActivatedDate = activatedDateTime;
            account.IsActive = isActive;
            account.AccountNumber=accountNumber;

            AccountTableInMemory.AddNewAccount(account);
            
            return account;
        

    }
    }
}

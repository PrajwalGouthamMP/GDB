using GDB.Business.Entities.Accounts;
using GDB.Business.Entities.Payees;
using GDB.Business.Entities.Transaction;
using GDB.Repositories.Store;
using GDB.Utilities.Validators.Exceptions;
using System.Numerics;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Threading.Channels;
using System.Xml.Linq;


namespace GDB.Repositories
{
    internal class AccountRepository : IAccountRepository
    {

        public AccountRepository()
        {
            Account account = GenerateAccountSeed();
            AccountsTableInMemory.AddAccount(account);
            account.Payees = PayeeTableInMemory.GetAllPayees();
            foreach(var payee in account.Payees)
            {
                if (payee.PayeeSource == PayeeSource.INTERNAL)
                {
                    Account account1 = new Savings();
                    account1.Accountnumber = payee.AccountNumber;
                    account1.Name = payee.PayeeName;
                    account1.ID = int.Parse(payee.AccountNumber.Substring(3, 4));
                    account1.IsActive = true;
                    AccountsTableInMemory.AddAccount(account1);
                }
               
            }
               
        }

        private Account GenerateAccountSeed()
        {
            Account account1 = new Savings(
            new DateTime(2025, 9, 30),   // DateOfBirth
            "Male",                      // Gender
            "656534127892",              // AadharNumber
            Privilege.Silver,            // Privilege
            "Prajwal Goutham",           // Name
            112233,                      // PinNumber
            50000,                        // Balance
            "6364121367",                // PhoneNumber
            "Prajwal@gmail.com",         // Email
            AccountType.Savings          // AccountType
                                          );

           
            account1.Accountnumber = "GDB2001";
            account1.ID = 2001;
            account1.IsActive= true;
            return account1;


        }
        #region Open
        /// <summary>
        /// Creates account in the database if not present
        /// </summary>
        /// <param name="account"></param>
        /// <returns></returns>
        public bool Open(Account account)
        {
            // Check if account already exists first
            if (CheckIfAccountIsAvailable(account))
            {
                try
                {
                    throw new AccountAlreadyExistsException("Account with this identifier already exists.");
                }
                catch (AccountAlreadyExistsException ex)
                {
                    Console.WriteLine(ex.Message);
                }
            }

            bool isAdded = AccountsTableInMemory.AddAccount(account);
            if (isAdded == false)
            {
                try
                {
                    throw new InternalServerErrorException("Account could not be created at this time. Please try again later.");
                }
                catch (InternalServerErrorException ex)
                {
                    Console.WriteLine(ex.Message);
                }
            }
            else
            {
                account.ID = AccountsTableInMemory.GenerateAccountNumber();
                account.Accountnumber = "GDB" + account.ID;
            }

            return isAdded;
        }
        #endregion

        #region CheckIfAccountIsAvailable
        /// <summary>
        /// Chcek's if the account already present in the bank for opening account
        /// </summary>
        /// <param name="account"></param>
        /// <returns></returns>
        public bool CheckIfAccountIsAvailable(Account account)
        {
            #region Comments - Steps
            //Here we need to make a call to the data store and return the result
            //Connect to DB

            //Execute my statement - Select

            //Get the status

            //Return the status
            #endregion

            bool isAvailable = false;

            foreach (var acc in AccountsTableInMemory.GetAccounts())
            {

                if (string.Equals(acc.GetUniqueIdentifier(), account.GetUniqueIdentifier()))
                {
                    return true;
                }
            }

            return isAvailable;
        }



        #endregion


        #region FindAccountIfItIsAvailaible
        /// <summary>
        /// Check's if the account is present in the bank to close
        /// </summary>
        /// <param name="accountNumber"></param>
        /// <returns></returns>
        public Account CheckIfAccountIsAvailable(int accountNumber)
        {

            var accountsList = AccountsTableInMemory.GetAccounts();
            var matchingAccount = accountsList.FirstOrDefault(account => account.ID == accountNumber);
            if (matchingAccount == null)
            {

                throw new AccountNotFoundException("Account Not Found");

            }
            return matchingAccount;
        }
        #endregion

        public bool Update(string accountNumber, double amount)
        {

            List<Account> accounts = AccountsTableInMemory.GetAccounts();
            Account foundAccount = accounts.First((account) => account.Accountnumber.Equals(accountNumber));
            foundAccount.Balance = amount;

            return true;

        }

        public List<Payee> GetAllPayees(string accountNumber)
        {
            return PayeeTableInMemory.GetAllPayees();

        }

        public List<Payee> GetAllPayeesFromDataBase(string accountNumber)
        {
            return null;

        }

        public List<TransferDTO> GetAllTranferLogs(string accountNumber, DateOnly date)
        {

            return TransferLog.GetTranfers(accountNumber, date);
        }

        #region Close
        /// <summary>
        /// Close the account if present and active in the bank
        /// </summary>
        /// <param name="accountNumber"></param>
        /// <returns></returns>
        public bool Close(int accountNumber)
        {
            bool status = false;

            // check if account is already available if not Exception
            Account accountObject = CheckIfAccountIsAvailable(accountNumber);
            // check if the account is in active state if not Exception
            // set active to false
            if (accountObject.IsActive)
            {
                accountObject.IsActive = false;
                accountObject.ClosedDate = DateTime.Now;
                status = true;
            }
            else
            {
                try
                {
                    throw new AccountAlreadyInactiveException("Account is already inactive");
                }
                catch (AccountAlreadyInactiveException ex)
                {
                    Console.WriteLine(ex.Message);
                }
            }
            return status;
        }



        #endregion
    }
}

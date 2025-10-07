using GDB.Business.Entities.Accounts;
using GDB.Business.Entities.Payees;
using GDB.Business.Entities.Transaction;
using GDB.Repositories;
using GDB.Utilities.Validators;
using GDB.Utilities.Validators.Exceptions;
using GDB.External.NPCI.API;
using GDB.External.Notification.API;
using GDB.Repositories.Store;


namespace GDB.Business.Services.Accounts
{
    public class AccountService : IAccountService
    {
        #region Properties
        private IAccountRepository accountRepository = null;
        #endregion

        #region Constructor
        public AccountService()
        {
            accountRepository = AccountRepositoryFactory.Create();
        }
        #endregion

        #region Core Functionalities
        /// <summary>
        /// Implements the business logic to open account
        /// </summary>
        /// <param name="account"></param>
        /// <returns></returns>
        public Account Open(Account account)
        {
            //Valdiate the data logic
            try
            {
                //Validate the data that was sent by client
                if (account is Savings)
                    ValidateAccountInfo((Savings)account);
                else if (account is Current)
                    ValidateAccountInfo((Current)account);

                //Check if this account already exists in our database
                CheckIfAccountIsAvailable(account, accountRepository);

                //Call the repository and store in Database
                accountRepository.Open(account);

                //Activate the account to set the status and activated date
                ActivateAccount(account);
            }
            catch (Exception ex) when (ex is InvalidNameException || ex is InvalidPhoneNumberException ||
                ex is InvalidEmailException || ex is InvalidPinNumberException || ex is InvalidBalanceException || ex is InvalidDateOfBirthException ||
                ex is InvalidDateOfBirthException || ex is InvalidGenderException || ex is InvalidAadharNumberException || ex is InvalidWebsiteException || ex is InvalidCompanyRegistrationNumberException)
            {
                throw ex;
            }

            //Return the updated account object
            return account;
        }


        /// <summary>
        /// Business logic implementation to close account
        /// </summary>
        /// <param name="accountNumber"></param>
        /// <returns></returns>
        public bool Close(string accountNumber)
        {
            bool status = false;

            // revalidate the data - starts with GDB and has 7 char in total
            bool valid = ValidateAccountNumber(accountNumber);

            // slice the string to contain only the 4 numbers
            accountNumber = accountNumber.Substring(3);

            // typecast the string to int
            int result = 0;
            int.TryParse(accountNumber, out result);

            // call repo to delete
            accountRepository.Close(result);

            return true;
        }


        /// <summary>
        /// Implements the business logic to Withdraw Amount From account
        /// </summary>
        /// <param name="withdrawDTO"></param>
        /// <returns></returns>
        public Account Withdraw(WithdrawDTO withdrawDTO)
        {

            try
            {

                ValidateAccountNumber(withdrawDTO.AccountNumber);

                ValidatePinNumber(withdrawDTO.PinNumber);

                ValidateAmount(withdrawDTO.AmountToWithdraw);

                //3.Check if account is available
                Account account = IsAccountAvailaible(withdrawDTO.AccountNumber);

                //4.Check if account is active
                CheckIfAccountActive(account);

                //5.Check if the pin number is valid
                CheckIfPinValid(account, withdrawDTO.PinNumber);

                //6.Check if I have sufficient funds
                CheckIfSufficientFundsExists(account, withdrawDTO.AmountToWithdraw);

                account.Balance -= withdrawDTO.AmountToWithdraw;

                return account;

            }
            catch (Exception ex) when (ex is InvalidAccountNumberException || ex is InvalidPinNumberException
              || ex is InvalidAmountSumException || ex is AccountNotFoundException || ex is AccountAlreadyInactiveException
                 || ex is InvalidAmountSumException)
            {
                throw ex;
            }







        }


        /// <summary>
        /// Implements the business logic to Deposit Amount to account
        /// </summary>
        /// <param name="depositDTO"></param>
        /// <returns></returns>
        public Account Deposit(DepositDTO depositDTO)
        {
            try
            {

                //2.Validate the Account Number and Amount to Deposit
                ValidateAccountNumber(depositDTO.AccountNumber);
                ValidateAmount(depositDTO.AmountToDeposit);

                //3.Check if account is available
                Account account = IsAccountAvailaible(depositDTO.AccountNumber);

                //4.Check if account is active
                CheckIfAccountActive(account);

                //5.Update the balance and store in the database
                account.Balance += depositDTO.AmountToDeposit;

                return account;
            }
            catch (Exception ex) when (ex is InvalidAccountNumberException
             || ex is InvalidAmountSumException || ex is AccountNotFoundException || ex is AccountAlreadyInactiveException)

            {
                throw ex;
            }
        }

        public bool Transfer(TransferDTO transferDTO)
        {
            /*
            12.send transaction notification for internal transfer.
            13.Update only in from account in case of external transfer
            14.Log the transfer details as info
            15.Log the exceptions as errors
            16.Log the transaction type and date of transaction in Log manager to store the logs
            17.Handle the exception
            return false;
            */
           
            
            try
            {
                // Check if account is
                Account account = IsAccountAvailaible(transferDTO.SenderAccount);

                // Check if the from account is active and the payee is active
                CheckIfAccountActive(account);

                //check if pin number is same as the account pin number
                CheckIfPinValid(account,account.PinNumber);

                // Check if sufficient funds exists
                CheckIfSufficientFundsExists(account,transferDTO.Amount);

                // validate the transfer limit on privilege
                ValidateTransactionLimit(account, transferDTO);



                // Check if activated date of payee is more than 24 hrs or not.
                // CheckIfPayeeIsActivated(transferDTO.payee);
                // Not implementing now


                if (transferDTO.Payee.PayeeSource == PayeeSource.INTERNAL)
                {
                    // check if payee(Benifeciary) is active if not throw PayeeInactive Exception
                    CheckIfPayeeIsActivated(transferDTO.Payee);
                    //update the balance in from account, only if transaction is internal (true) otherwise throw exception
                   
                    UpdateAccountBalance(account.Accountnumber, transferDTO.Amount, "Debit");

                    // Check if PayeeAccount is Active
                    CheckIfAccountActive(transferDTO.Payee.AccountNumber);

                    // Update the balance for the Payees Account
                    UpdateAccountBalance(transferDTO.Payee.AccountNumber, transferDTO.Amount, "Credit");



                }
                else
                {
                    // Deduct the amount from the sender account

                    UpdateAccountBalance(account.Accountnumber, transferDTO.Amount, "Debit");
                    if (!SubmitToNPCI(transferDTO))
                    {
                        // We are unable to send money so credit back to senders account
                        UpdateAccountBalance(account.Accountnumber, transferDTO.Amount, "Credit");
                        SendNotificationToUser(transferDTO, "Failure");
                        throw new UnableToTransferAmountException();
                    }
                }

                // This has to be in Separate Task (async , await)
                SendNotificationToUser(transferDTO,"Sucess");

                ProcessTransactionDetails(transferDTO);



            }
            catch (Exception ex) when (ex is UnableToTransferAmountException || ex is AccountNotFoundException ||
            ex is AccountAlreadyInactiveException || ex is InvalidPinNumberException ||
            ex is InvalidAmountSumException || ex is LimitExceedingException || ex is PayeeIsInactiveException )
            
            {
                SendNotificationToUser(transferDTO, "Failure");
                throw ex;
            }
           
            return true;

        }

        public List<Payee> GetPayees(string accountNumber)
        {
            return accountRepository.GetAllPayees(accountNumber);
        }

        public bool SubmitToNPCI(TransferDTO transfer)
        {
            NPCIController.ProcessNPCIRequest(transfer);
            return true;
        }

        public void ProcessTransactionDetails(TransferDTO transferDTO)
        {
            TransferLog.AddTransaction(transferDTO.SenderAccount, transferDTO);
        }

        public void SendNotificationToUser(TransferDTO trasferDTO,string status)
        {
            AccountNotificationController.SendNotification(trasferDTO,status);
        }
        #endregion

        #region ActivateAccount
        /// <summary>
        /// Activates account if not exsts in bank
        /// </summary>
        /// <param name="account"></param>
        /// <returns></returns>
        /// <exception cref="AccountAlreadyActivatedException"></exception>
        protected bool ActivateAccount(Account account)
        {
            if (account.IsActive)
                throw new AccountAlreadyActivatedException("Account is already activated.");

            account.IsActive = true;
            account.ActivatedDate = DateTime.Now;

            return account.IsActive;
        }
        #endregion

        #region Business Validation Logics
       
        /// <summary>
        /// Checks aadhar with govt api to validate
        /// </summary>
        /// <param name="aadharNumber"></param>
        /// <returns></returns>
        /// <exception cref="InvalidAadharNumberException"></exception>
        protected bool ValidateAadharNumber(string aadharNumber)
        {
            //Here we are making a call to the component we have written
            //This component is internally calling the external API
            //If theres any change to call external API, we will change it in the component
            //This class doesnt get affected
            if (!External.Aadhar.API.AadharController.ValidateAadhar(aadharNumber))
                throw new InvalidAadharNumberException("Invalid Aadhar Number. Please enter a valid Aadhar Number.");

            return true;
        }
    

  
        /// <summary>
        /// Ensures age is greater than 18
        /// </summary>
        /// <param name="dateOfBirth"></param>
        /// <returns></returns>
        /// <exception cref="InvalidDateOfBirthException"></exception>
        protected bool IsAgeValid(DateTime dateOfBirth)
        {
            if (DateTime.Now.Year - dateOfBirth.Year < 18)
            {
                throw new InvalidDateOfBirthException("Invalid Date Of Birth. Age should be greater than 18 years.");
            }

            return true;
        }
       


        /// <summary>
        /// Checks if account already present in bank
        /// </summary>
        /// <param name="account"></param>
        /// <param name="accountRepository"></param>
        /// <returns></returns>
        protected bool CheckIfAccountIsAvailable(Account account, IAccountRepository accountRepository)
        {
            return accountRepository.CheckIfAccountIsAvailable(account);
        }
       

      
        /// <summary>
        /// Checks company registration number with governmet api
        /// </summary>
        /// <param name="companyRegistrationNumber"></param>
        /// <returns></returns>
        /// <exception cref="InvalidCompanyRegistrationNumberException"></exception>
        protected bool ValidateRegistrationNumber(string companyRegistrationNumber)
        {
            //Here we are making a call to the component we have written
            //This component is internally calling the external API
            //If theres any change to call external API, we will change it in the component
            //This class doesnt get affected
            if (!External.CompanyRegistration.API.CompanyRegistrationController.ValidateCompanyRegistrationNumber(companyRegistrationNumber))
                throw new InvalidCompanyRegistrationNumberException("Invalid Company Registration Number; Please provide a correct number");

            return true;
        }
       

        
        /// <summary>
        /// Validate account number is in specified format
        /// </summary>
        /// <param name="accountNumber"></param>
        /// <returns></returns>
        /// <exception cref="InvalidAccountNumberException"></exception>
        public bool ValidateAccountNumber(string accountNumber)
        {
            bool result = false;

            if (!accountNumber.StartsWith("GDB"))
            {
                throw new InvalidAccountNumberException("Account Number should start with GDB");
            }
            if (accountNumber.Length != 7)
            {
                throw new InvalidAccountNumberException("Account Number should be 7 characters in length");
            }
            else
            {
                result = true;
            }
            return result;
        }


        #endregion


        #region Helper Utilities

        public bool UpdateAccountBalance(string accountNumber,double balance,string operation)
        {
            double amount = 0;
            Account account = IsAccountAvailaible(accountNumber);
            
            if(operation.Equals("Credit"))
                amount= account.Balance + balance;
            else if(operation.Equals("Debit"))
                amount= account.Balance - balance;

                return accountRepository.Update(accountNumber, amount);
        }
        protected bool  CheckIfPayeeIsActivated(Payee payee)
        {
                if ((DateTime.Now - payee.ActivatedDate).TotalHours <= 24)
                    throw new PayeeIsInactiveException();
                return true;
        }
        protected bool ValidateTransactionLimit(Account account,TransferDTO transferDTO)
        {
            double totalTransactionPerDay = 0;
            double limit = AccountPrevilegManager.GetDailyTransferLimit(account.AccountType, account.Privilege);

            List<TransferDTO> trasfersDoneForADay = GetTransferInfo(transferDTO.SenderAccount, DateOnly.FromDateTime(DateTime.Today));

            totalTransactionPerDay = GetTotalTransdersDoneForTheDay(trasfersDoneForADay);

            return CheckIfTransactionLimitExceeded(transferDTO.Amount,limit,totalTransactionPerDay);
            
        }


        protected bool CheckIfTransactionLimitExceeded(double amountToTransfer, double limit, double totalTransactionPerDay)
        {
            if( totalTransactionPerDay +  amountToTransfer > limit)
                throw new LimitExceedingException("Sorry .. !! Your Daily Payment Limit is Exceeded .. Please try again tommorow");
            return true;
        }

        protected double GetTotalTransdersDoneForTheDay(List<TransferDTO> trasfersDoneForADay)
        {
            double totalTransactionPerDay = 0;
            foreach (TransferDTO transferDto in trasfersDoneForADay)
            {
                totalTransactionPerDay += transferDto.Amount;
            }
            return totalTransactionPerDay;
        }

        protected List<TransferDTO> GetTransferInfo(string accountNumber,DateOnly date)
        {
            return accountRepository.GetAllTranferLogs(accountNumber,date);
        }

        
        /// <summary>
        /// Validates the savings account information with the validators defined in utilities
        /// </summary>
        /// <param name="account"></param>
        /// <returns></returns>
        protected bool ValidateAccountInfo(Savings account)
        {
            // variables declaration
            AccountType accountType = AccountType.Savings;
            var accountValidator = (SavingsValidator)AccountValidatorFactory.GetValidator(accountType);

            //Name
            accountValidator.IsNameValid(account.Name);

            //Email
            accountValidator.IsEmailValid(account.Email);

            //Phone Number
            accountValidator.IsPhoneNumberValid(account.PhoneNumber);

            //Pin Number
            accountValidator.IsPinNumberValid(account.PinNumber);

            //Balance
            accountValidator.IsOpeningBalanceValid(account.Balance, AccountType.Savings);

            //Date of Birth
            accountValidator.IsDateOfBirthValid(account.DateOfBirth);

            //Aadhar Number
            accountValidator.IsAadharNumberValid(account.AadharNumber);

            //Gender
            accountValidator.IsGenderValid(account.Gender);

            //Validate age as part of business logic
            IsAgeValid(account.DateOfBirth);

            //Validate business logic and call the APIs to validate Aadhar / Company Registration Number
            ValidateAadharNumber(account.AadharNumber);

            return true;
        }
     

     
        /// <summary>
        /// validates Current account information with the validators defiend in utilities
        /// </summary>
        /// <param name="account"></param>
        /// <returns></returns>
        protected bool ValidateAccountInfo(Current account)
        {
            // variables declaration
            AccountType accountType = AccountType.Current;
            var accountValidator = (CurrentValidator)AccountValidatorFactory.GetValidator(accountType);

            //Name
            accountValidator.IsNameValid(account.Name);

            //Email
            accountValidator.IsEmailValid(account.Email);

            //Phone Number
            accountValidator.IsPhoneNumberValid(account.PhoneNumber);

            //Pin Number
            accountValidator.IsPinNumberValid(account.PinNumber);

            //Balance
            accountValidator.IsOpeningBalanceValid(account.Balance, AccountType.Savings);

            //Website 
            accountValidator.IsWebsiteValid(account.Website);

            //Registration Number
            accountValidator.IsCompanyRegistrationNumberValid(account.RegistrationNumber);

            ValidateRegistrationNumber(account.RegistrationNumber);


            return true;
        }


        /// <summary>
        /// validates whether the Pin Number matches the pattern
        /// </summary>
        /// <param name="pinNumber"></param>
        /// <returns></returns>
        public bool ValidatePinNumber(int pinNumber)
        {
            IAccountValidator accountValidator = AccountValidatorFactory.GetValidator(AccountType.Current);

            return accountValidator.IsPinNumberValid(pinNumber);

        }


        /// <summary>
        /// validates whether the Amount is Proper
        /// </summary>
        /// <param name="amount"></param>
        /// <returns></returns>
        public bool ValidateAmount(double amount)
        {
            if (amount < 0)
                throw new InvalidAmountSumException("Amount value cannot be negative");

            return true;

        }


        /// <summary>
        /// validates whether Account is availaible in the database
        /// </summary>
        /// <param name="accountNumber"></param>
        /// <returns></returns>
        public Account IsAccountAvailaible(string accountNumber)
        { 
            int result = 0;
            int.TryParse(accountNumber.Substring(3,4), out result);
            return accountRepository.CheckIfAccountIsAvailable(result);
            

        }


        /// <summary>
        /// Validates whether Account is Active
        /// </summary>
        /// <param name="account"></param>
        /// <returns></returns>
        public bool CheckIfAccountActive(Account account)
        {
            if (!account.IsActive)
                throw new AccountAlreadyInactiveException("Sorry ..!! Your Account is Inactive .. Please Activate");
            return true;
        }

        public bool CheckIfAccountActive(string accountNumber)
        {
            Account account = IsAccountAvailaible(accountNumber);
            return CheckIfAccountActive(account);
        }

        /// <summary>
        /// Checks whether user provided pin matches the account pin number
        /// </summary>
        /// <param name="account"></param>
         /// <param name="withdrawDTO"></param>
        /// <returns></returns>
        public bool CheckIfPinValid(Account account,int pinNumber)
        {
         
           if(account.PinNumber != pinNumber)
            {
                throw new WrongPinException("Invalid Pin");
            }
           return true;
        }

        /// <summary>
        /// Checks whether requested amount is availaible in the account to be withdrawn
        /// </summary>
        /// <param name="account"></param>
        /// <param name="withdrawDTO"></param>
        /// <returns></returns>
        public bool CheckIfSufficientFundsExists(Account account,double amount)
        {
            double remainingBalance= account.Balance -amount;
            IAccountValidator accountValidator= AccountValidatorFactory.GetValidator(account.AccountType);

            accountValidator.IsOpeningBalanceValid(remainingBalance, account.AccountType);
            return true;

        }


        #endregion




    }
}

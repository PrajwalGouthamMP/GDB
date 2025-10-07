

using GDB.API;
using GDB.Business.Entities.Accounts;
using GDB.Business.Entities.Payees;
using GDB.Business.Entities.Transaction;
using GDB.Utilities.Validators;
using GDB.Utilities.Validators.Exceptions;
using System.Globalization;
using System.Numerics;
using System.Text.RegularExpressions;

namespace GDB.UI.ConsoleApp
{
    internal class AccountUI
    {
        #region Properties
        private AccountController accountController = null;
        #endregion

        #region Constructor
        public AccountUI()
        {
            accountController = new AccountController();
        }
        #endregion

        #region Core Functionalities

     

        /// <summary>
        /// Opens a new account (Version 2) using modular methods for validation and processing.
        /// </summary>
        protected void OpenV2()
        {
            PrintHeader("Open Account");

            // Accept account type
            string accountType = GetAccountType();

            // Accept Account information
            Account account = GetAccountInfo(accountType);

            // Process account information
            account = accountController.Open(account);

            // Display Open Transaction information
            PrintSuccess("Account opened successfully!");
            DisplayAccountInfo(account);
        }

        /// <summary>
        /// Closes an existing account after validation.
        /// </summary>
        protected void CloseAccount()
        {
            PrintHeader("Close Account");

            string accountNumber = GetAccountNumber();
            try
            {
                if (string.IsNullOrEmpty(accountNumber))
                {
                    throw new InvalidAccountNumberException("Account Number cannot be empty");
                }

                bool valid = ValidateAccountNumber(accountNumber);
                if (valid)
                {
                    bool success = accountController.Close(accountNumber);
                }

                PrintSuccess("Account Closed Successfully!");
            }
            catch (InvalidAccountNumberException ex)
            {
                PrintError(ex.Message);
            }
        }

        /// <summary>
        /// Withdraws money from an account.
        /// </summary>
        protected void Withdraw()
        {
            PrintHeader("Withdraw");

            string accountNumber = "";
            int pinNumber = 0;
            double withdrawAmount = 0;

            try
            {
                WithdrawDTO withdrawDTO = GetWithdrawInfo(ref accountNumber, ref pinNumber, ref withdrawAmount);
                Account account = accountController.Withdraw(withdrawDTO);

                PrintSuccess("Withdrawal successful!");
                DisplayAccountInfo(account);
            }
            catch (Exception ex)
            {
                PrintError(ex.Message);
            }
        }

        /// <summary>
        /// Deposits money into an account.
        /// </summary>
        protected void Deposit()
        {
            PrintHeader("Deposit");

            try
            {
                var depositDTO = GetDepositDetails();
                Account account = accountController.Deposit(depositDTO);

                PrintSuccess("Deposit successful!");
                DisplayAccountInfo(account);
            }
            catch (Exception ex)
            {
                PrintError(ex.Message);
            }
        }

        /// <summary>
        /// Transfers money between accounts.
        /// </summary>
        protected void Transfer()
        {
            PrintHeader("Transfer");

            string senderAccountNumber = "";
            int pinNumber = 0;
            double amountToTransfer = 0;
            TransferMode transferMode = TransferMode.NEFT;

            try
            {
                TransferDTO transferDTO = GetTransferDetails(ref senderAccountNumber, ref pinNumber, ref amountToTransfer, ref transferMode);
                List<Payee> payees = GetPayees(senderAccountNumber);

                int userChoice = DisplayPayeesInformationAndGetUserChoice(payees);
                Payee selectedPayee = payees[userChoice - 1];

                transferDTO.Payee = selectedPayee;
                bool status = accountController.Transfer(transferDTO);

                DisplayTranferStatus(status, transferDTO);
            }
            catch (Exception ex)
            {
                PrintError(ex.Message);
            }
        }

        /// <summary>
        /// Displays the status of a transfer.
        /// </summary>
        private void DisplayTranferStatus(bool status, TransferDTO transferDTO)
        {
            if (status)
                PrintSuccess($"The amount of {transferDTO.Amount} has been credited to {transferDTO.Payee.AccountNumber} successfully!");
            else
                PrintError("Transaction Error: Cannot transfer the amount.");
        }

        #endregion

        #region Start Point

        /// <summary>
        /// Entry point for the console UI. Displays menu and handles user choices.
        /// </summary>
        public void Start()
        {
            int choice = 1;
            while (choice != 0)
            {
                Console.Clear();
                PrintHeader("Welcome to Global Digital Bank");

                Console.WriteLine("Please choose an option:");
                Console.WriteLine(" 1. Open an Account");
                Console.WriteLine(" 2. Close Account");
                Console.WriteLine(" 3. Withdraw");
                Console.WriteLine(" 4. Deposit");
                Console.WriteLine(" 5. Transfer");
                Console.WriteLine(" 0. Exit");
                Console.Write("\nEnter your choice: ");

                if (!int.TryParse(Console.ReadLine(), out choice))
                {
                    PrintError("Invalid input. Please enter a number.");
                    continue;
                }

                switch (choice)
                {
                    case 1: OpenV2(); break;
                    case 2: CloseAccount(); break;
                    case 3: Withdraw(); break;
                    case 4: Deposit(); break;
                    case 5: Transfer(); break;
                    case 0: PrintSuccess("Thank you for using Global Digital Bank! Goodbye."); break;
                    default: PrintError("Invalid choice! Please try again."); break;
                }

                if (choice != 0)
                {
                    Console.WriteLine("\nPress any key to return to the main menu...");
                    Console.ReadKey();
                }
            }
        }

        #endregion

        #region Helper Utilities
       

        private int SelectPayee()
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("─────────────────────────────────────────────");
            Console.WriteLine(" Please enter which payee you want to transfer money to");
            Console.WriteLine("─────────────────────────────────────────────");
            Console.ResetColor();

            int userChoice = int.Parse(Console.ReadLine());
            return userChoice;
        }

        protected TransferDTO GetTransferDetails(ref string senderAccountNumber, ref int pinNumber, ref double amountToTransfer, ref TransferMode transferMode)
        {
            senderAccountNumber = GetAccountNumber();
            pinNumber = GetPinNumber();
            amountToTransfer = GetAmountToBeProcessed();
            transferMode = GetTransferMode();

            return new TransferDTO()
            {
                SenderAccount = senderAccountNumber,
                PinNumber = pinNumber,
                Amount = amountToTransfer,
                TransferMode = transferMode
            };
        }

        TransferMode GetTransferMode()
        {
            string transferChoice = string.Empty;
            TransferMode userTransferMode;

            while (true)
            {
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine("─────────────────────────────────────────────");
                Console.WriteLine(" Select the transfer mode:");
                Console.WriteLine(" 1. NEFT \n 2. IMPS \n 3. RTGS");
                Console.WriteLine("─────────────────────────────────────────────");
                Console.ResetColor();

                transferChoice = Console.ReadLine()?.Trim().ToUpper();

                try
                {
                    if (Enum.TryParse<TransferMode>(transferChoice, true, out TransferMode transferType))
                    {
                        userTransferMode = transferType;
                        break;
                    }
                    else
                    {
                        throw new InvalidTransferTypeException("Transfer Mode can be either NEFT, RTGS, or IMPS.");
                    }
                }
                catch (InvalidTransferTypeException ex)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine($"Error: {ex.Message}");
                    Console.ResetColor();
                }
            }

            return userTransferMode;
        }

        protected List<Payee> GetPayees(string accountNumber)
        {
            return accountController.GetPayees(accountNumber);
        }

        protected int DisplayPayeesInformationAndGetUserChoice(List<Payee> payees)
        {
            int userChoice = -1;
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("─────────────────────────────────────────────");
            Console.WriteLine(" Payees available to transfer amount:");
            Console.WriteLine("─────────────────────────────────────────────");
            Console.ResetColor();

            do
            {
                for (int i = 0; i < payees.Count; i++)
                {
                    Console.WriteLine($"{i + 1}. {payees[i].PayeeName} - {payees[i].AccountNumber} ({payees[i].BankName})");
                }

                Console.WriteLine("─────────────────────────────────────────────");
                Console.Write("Enter the number of the payee you want to transfer money to: ");
                userChoice = int.Parse(Console.ReadLine());

                if ((userChoice < 1) || (userChoice > payees.Count))
                    throw new InvalidPayeeSelectedException("⚠ Please select a valid payee.");
                else
                    break;
            } while (true);

            return userChoice;
        }

        public string GetAccountNumber()
        {
            string accountNumber = "";
            do
            {
                try
                {
                    Console.ForegroundColor = ConsoleColor.Cyan;
                    Console.WriteLine("─────────────────────────────────────────────");
                    Console.WriteLine(" Enter your Account Number: ");
                    Console.WriteLine("─────────────────────────────────────────────");
                    Console.ResetColor();

                    accountNumber = Console.ReadLine();
                    if (ValidateAccountNumber(accountNumber))
                        break;
                }
                catch (InvalidAccountNumberException ex)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine($"Error: {ex.Message}");
                    Console.ResetColor();
                }

            } while (true);

            return accountNumber;
        }

        public int GetPinNumber()
        {
            int pinNumber;
            IAccountValidator accountValidator = AccountValidatorFactory.GetValidator(AccountType.Current);

            while (true)
            {
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine("─────────────────────────────────────────────");
                Console.Write(" Enter your PIN number: ");
                Console.WriteLine("\n─────────────────────────────────────────────");
                Console.ResetColor();

                pinNumber = int.Parse(Console.ReadLine());

                try
                {
                    if (accountValidator.IsPinNumberValid(pinNumber))
                        break;
                }
                catch (InvalidPinNumberException ex)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine($"Error: {ex.Message}");
                    Console.ResetColor();
                }
            }

            return pinNumber;
        }

        public double GetAmountToBeProcessed()
        {
            double amount = 0;

            do
            {
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine("─────────────────────────────────────────────");
                Console.Write(" Enter the Amount: ");
                Console.WriteLine("\n─────────────────────────────────────────────");
                Console.ResetColor();

                amount = double.Parse(Console.ReadLine());

                try
                {
                    if (amount < 0)
                        throw new InvalidAmountSumException("Amount value cannot be negative.");
                    else
                        break;
                }
                catch (InvalidAmountSumException ex)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine($"Error: {ex.Message}");
                    Console.ResetColor();
                }
            } while (true);

            return amount;
        }

        public bool ValidateAccountNumber(string accountNumber)
        {
            if (!accountNumber.StartsWith("GDB"))
            {
                throw new InvalidAccountNumberException("Account Number should start with 'GDB'.");
            }
            if (accountNumber.Length != 7)
            {
                throw new InvalidAccountNumberException("Account Number should be 7 characters in length.");
            }
            return true;
        }

        public void DisplayAccountInfo(Account account)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("==================== Account Details ====================");
            Console.ResetColor();

            if (account is Savings savingsAccount)
            {
                PrintSavingsAccountDetails(savingsAccount);
            }
            else if (account is Current currentAccount)
            {
                PrintCurrentAccountDetails(currentAccount);
            }
            else
            {
                throw new InvalidAccountTypeException();
            }
        }

        protected void PrintSavingsAccountDetails(Savings account)
        {
            Console.WriteLine($"Account Holder Name  : {account.Name}");
            Console.WriteLine($"Account Number       : {account.Accountnumber}");
            Console.WriteLine($"Activated Date       : {account.ActivatedDate}");
            Console.WriteLine($"Balance              : {account.Balance}");
        }

        protected void PrintCurrentAccountDetails(Current account)
        {
            Console.WriteLine($"Account Holder Name  : {account.Name}");
            Console.WriteLine($"Company Name         : {account.CompanyName}");
            Console.WriteLine($"Account Number       : {account.Accountnumber}");
            Console.WriteLine($"Activated Date       : {account.ActivatedDate}");
            Console.WriteLine($"Balance              : {account.Balance}");
        }

        protected WithdrawDTO GetWithdrawInfo(ref string accountNumber, ref int pinNumber, ref double withdrawAmount)
        {
            accountNumber = GetAccountNumber();
            pinNumber = GetPinNumber();
            withdrawAmount = GetAmountToBeProcessed();

            return new WithdrawDTO()
            {
                AccountNumber = accountNumber,
                PinNumber = pinNumber,
                AmountToWithdraw = withdrawAmount
            };
        }

        public DepositDTO GetDepositDetails()
        {
            string accountNumber = GetAccountNumber();
            double amountToDeposit = GetAmountToBeProcessed();

            return new DepositDTO(accountNumber, amountToDeposit);
        }

        /// <summary>
        /// Gets the type of account (Savings or Current) from the user.
        /// </summary>
        /// <returns>Returns the selected account type as a string (e.g. "Savings" or "Current").</returns>
        protected string GetAccountType()
        {
            while (true)
            {
              

                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine("Please choose an account type:");
                Console.WriteLine(" 1. Savings");
                Console.WriteLine(" 2. Current");
                Console.Write("Enter choice (Savings / Current): ");
                Console.ResetColor();

                string accountTypeChoice = Console.ReadLine()?.Trim();

                if (string.IsNullOrEmpty(accountTypeChoice))
                {
                    PrintError("Input cannot be empty. Please enter 'Savings' or 'Current'.");
                    continue;
                }

                if (Enum.TryParse<AccountType>(accountTypeChoice, true, out _))
                {
                    return accountTypeChoice;
                }
                else
                {
                    PrintError("Account type can either be 'Savings' or 'Current'. Please try again.");
                }
            }
        }

        /// <summary>
        /// Collects account information based on the account type.
        /// </summary>
        /// <param name="accountType">String representing account type ("Savings" or "Current").</param>
        /// <returns>Returns a constructed Account object (Savings or Current) filled with user-provided and validated data.</returns>
        /// <exception cref="InvalidAccountTypeException"></exception>
        protected Account GetAccountInfo(string accountType)
        {
            PrintHeader("Please Enter Your Information");

            string name = String.Empty;
            string phoneNumber = String.Empty;
            int pinNumber = 0;
            string email = String.Empty;
            double balance = 0.0;
            Privilege privilege = Privilege.None;
            Account account = null;

            // Parse the provided accountType into the enum (case-insensitive)
            if (!Enum.TryParse<AccountType>(accountType, true, out AccountType userAccountType))
                throw new InvalidAccountTypeException("Account type can either be Savings or Current");

            // Reuse your existing validation flow (no logic changes)
            AcceptAccountInfo(ref name, ref email, ref privilege, ref phoneNumber, ref pinNumber, ref balance, userAccountType);

            // Create the correct concrete account using your existing methods
            if (userAccountType == AccountType.Savings)
                account = GetSavingsAccountInfo(name, email, privilege, phoneNumber, pinNumber, balance);
            else if (userAccountType == AccountType.Current)
                account = GetCurrentAccountInfo(name, email, privilege, phoneNumber, pinNumber, balance);
            else
                throw new InvalidAccountTypeException();

            return account;
        }

        /// <summary>
        /// Accepts common account information from the user.
        /// </summary>
        protected void AcceptAccountInfo(ref string name, ref string email, ref Privilege privilege,
                                         ref string phoneNumber, ref int pinNumber, ref double balance,
                                         AccountType accountType)
        {
            var accountValidator = AccountValidatorFactory.GetValidator(accountType);

            // Name
            while (true)
            {
                Console.Write("Enter your Name: ");
                name = Console.ReadLine();
                try
                {
                    if (accountValidator.IsNameValid(name))
                        break;
                }
                catch (InvalidNameException ex)
                {
                    PrintError(ex.Message);
                }
            }

            // Email
            while (true)
            {
                Console.Write("Enter your Email: ");
                email = Console.ReadLine();
                try
                {
                    if (accountValidator.IsEmailValid(email))
                        break;
                }
                catch (InvalidEmailException ex)
                {
                    PrintError(ex.Message);
                }
            }

            // Phone number
            while (true)
            {
                Console.Write("Enter your Phone Number: ");
                phoneNumber = Console.ReadLine();
                try
                {
                    if (accountValidator.IsPhoneNumberValid(phoneNumber))
                        break;
                }
                catch (InvalidPhoneNumberException ex)
                {
                    PrintError(ex.Message);
                }
            }

            // Pin
            while (true)
            {
                Console.Write("Enter your PIN: ");
                pinNumber = int.Parse(Console.ReadLine());
                try
                {
                    if (accountValidator.IsPinNumberValid(pinNumber))
                        break;
                }
                catch (InvalidPinNumberException ex)
                {
                    PrintError(ex.Message);
                }
            }

            // Privilege
            while (true)
            {
                Console.Write("Enter Privilege (Silver / Gold / Premium): ");
                string input = Console.ReadLine();
                try
                {
                    if (Enum.TryParse<Privilege>(input, true, out var parsedPrivilege))
                    {
                        privilege = parsedPrivilege;
                        break;
                    }
                    else
                    {
                        throw new InvalidPrivilegeException("Invalid Privilege");
                    }
                }
                catch (InvalidPrivilegeException ex)
                {
                    PrintError(ex.Message);
                }
            }

            // Balance
            while (true)
            {
                Console.Write("Enter Initial Balance: ");
                balance = double.Parse(Console.ReadLine());
                try
                {
                    if (accountValidator.IsAmountValid(balance))
                        break;
                }
                catch (InvalidBalanceException ex)
                {
                    PrintError(ex.Message);
                }
            }
        }

        /// <summary>
        /// Collects details required for opening a Savings account.
        /// </summary>
        protected Savings GetSavingsAccountInfo(string name, string email, Privilege privilege,
                                                string phoneNumber, int pinNumber, double balance)
        {
            var accountValidator = (SavingsValidator)AccountValidatorFactory.GetValidator(AccountType.Savings);

            DateTime dateOfBirth;
            string gender;
            string aadharNumber;

            // Date of Birth
            while (true)
            {
                Console.Write("Enter your Date of Birth (yyyy-MM-dd): ");
                if (DateTime.TryParse(Console.ReadLine(), out dateOfBirth))
                {
                    try
                    {
                        if (accountValidator.IsDateOfBirthValid(dateOfBirth))
                            break;
                    }
                    catch (InvalidDateOfBirthException ex)
                    {
                        PrintError(ex.Message);
                    }
                }
                else
                {
                    PrintError("Invalid date format.");
                }
            }

            // Gender
            while (true)
            {
                Console.Write("Enter your Gender: ");
                gender = Console.ReadLine();
                try
                {
                    if (accountValidator.IsGenderValid(gender))
                        break;
                }
                catch (InvalidGenderException ex)
                {
                    PrintError(ex.Message);
                }
            }

            // Aadhar
            while (true)
            {
                Console.Write("Enter your Aadhar Number: ");
                aadharNumber = Console.ReadLine();
                try
                {
                    if (accountValidator.IsAadharNumberValid(aadharNumber))
                        break;
                }
                catch (InvalidAadharNumberException ex)
                {
                    PrintError(ex.Message);
                }
            }

            return new Savings(dateOfBirth, gender, aadharNumber,
                               privilege, name, pinNumber, balance,
                               phoneNumber, email, AccountType.Savings);
        }

        /// <summary>
        /// Collects details required for opening a Current account.
        /// </summary>
        protected Current GetCurrentAccountInfo(string name, string email, Privilege privilege,
                                                string phoneNumber, int pinNumber, double balance)
        {
            var accountValidator = (CurrentValidator)AccountValidatorFactory.GetValidator(AccountType.Current);

            string companyRegistrationNumber;
            string website;
            string companyName;

            // Company Registration Number
            while (true)
            {
                Console.Write("Enter your Company Registration Number: ");
                companyRegistrationNumber = Console.ReadLine();
                try
                {
                    if (accountValidator.IsCompanyRegistrationNumberValid(companyRegistrationNumber))
                        break;
                }
                catch (InvalidCompanyRegistrationNumberException ex)
                {
                    PrintError(ex.Message);
                }
            }

            // Website
            while (true)
            {
                Console.Write("Enter your Company Website: ");
                website = Console.ReadLine();
                try
                {
                    if (accountValidator.IsWebsiteValid(website))
                        break;
                }
                catch (InvalidWebsiteException ex)
                {
                    PrintError(ex.Message);
                }
            }

            // Company Name
            while (true)
            {
                Console.Write("Enter your Company Name: ");
                companyName = Console.ReadLine();
                try
                {
                    if (accountValidator.IsNameValid(companyName))
                        break;
                }
                catch (InvalidNameException ex)
                {
                    PrintError(ex.Message);
                }
            }

            return new Current(companyName, website, companyRegistrationNumber,
                               privilege, name, pinNumber, balance,
                               phoneNumber, email, AccountType.Current);
        }


        #endregion

        #region Helper UI Methods

        private void PrintHeader(string title)
        {
           
            Console.WriteLine("============================================================");
            Console.WriteLine($" {title.ToUpper()}");
            Console.WriteLine("============================================================\n");
        }

        private void PrintError(string message)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"\n {message}\n");
            Console.ResetColor();
        }

        private void PrintSuccess(string message)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"\n {message}\n");
            Console.ResetColor();
        }

        #endregion
    }
}


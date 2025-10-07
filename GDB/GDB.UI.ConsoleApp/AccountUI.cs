using GDB.API;
using GDB.Business.Entities;
using GDB.Utilities.Exceptions;
using GDB.Utilities.Validators;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Numerics;
using System.Reflection;
using System.Security;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Xml.Linq;
using static System.Runtime.InteropServices.JavaScript.JSType;


namespace GDB.UI.ConsoleApp
{
    public class AccountUI
    {
        protected void OpenV1()
        {
            // Accept Account type
            Console.WriteLine("Enter the account type you wish to open - Savings Or Current");
            string accountType = Console.ReadLine();

            string name;
            string phone;
            string email;
            double balance = 0;

            string gender;
            DateTime dateOfBirth;
            string aadhar;

            string company;
            string website;
            string regNumber;




            #region Accept user name and validate
            do
            {
                Console.Write("Enter Name: ");
                name = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(name))
                {
                    Console.WriteLine(" Name cannot be null or empty.");
                    continue;
                }

                if (name.Length <= 2)
                {
                    Console.WriteLine(" Name must be more than 2 characters.");
                    continue;
                }

                if (!Regex.IsMatch(name, @"^[a-zA-Z\s'.,]+$"))
                {
                    Console.WriteLine(" Name can only contain letters, spaces, and (' , .).");
                    continue;
                }

                break;
            } while (true);

            #endregion

            #region Accept Phone Number and validate
            do
            {
                Console.Write("Enter Phone Number: ");
                phone = Console.ReadLine();

                if (!Regex.IsMatch(phone, @"^\d{10}$"))
                {
                    Console.WriteLine(" Phone number must be a 10-digit positive number.");
                    continue;
                }

                break;
            } while (true);

            #endregion


            #region Accept Email and Validate
            do
            {
                Console.Write("Enter Email: ");
                email = Console.ReadLine();

                if (!Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
                {
                    Console.WriteLine(" Invalid email address.");
                    continue;
                }

                break;
            } while (true);

            #endregion





            if (accountType.Equals("Savings", StringComparison.OrdinalIgnoreCase))
            {

                do
                {

                    Console.Write("Enter Date of Birth (yyyy-MM-dd): ");
                    if (!DateTime.TryParse(Console.ReadLine(), out dateOfBirth))
                    {
                        Console.WriteLine(" Invalid date format.");
                        continue;
                    }

                    if (dateOfBirth > DateTime.Now)
                    {
                        Console.WriteLine(" Date of birth cannot be greater than current date.");
                        continue;
                    }

                    break;
                } while (true);

                Console.WriteLine("Enter your Gender");
                gender = Console.ReadLine();


                do
                {
                    if (!string.Equals(gender, "Male", StringComparison.OrdinalIgnoreCase) &&
        !string.Equals(gender, "Female", StringComparison.OrdinalIgnoreCase) &&
        !string.Equals(gender, "Prefer not to say", StringComparison.OrdinalIgnoreCase))
                    {
                        Console.WriteLine("❌ Invalid input. Please enter either 'Male', 'Female', or 'Prefer not to say'.");
                        continue;
                    }

                } while (true);


            }
            else
            {
               
                    Console.WriteLine("Enter your Company Name : ");
                    company = Console.ReadLine();
               


                do
                {
                    Console.Write("Enter Website URL: ");
                    website = Console.ReadLine();

                    if (!Uri.IsWellFormedUriString(website, UriKind.Absolute))
                    {
                        Console.WriteLine(" Invalid website URL.");
                        continue;
                    }

                    break;
                } while (true);




                do
                {

                    Console.Write("Enter Registration Number: ");
                    regNumber = Console.ReadLine();

                    if (regNumber.Length != 8 || !Regex.IsMatch(regNumber, @"^[a-zA-Z0-9]{8}+$"))
                    {
                        Console.WriteLine(" Registration Number must contain only 8 characters wither letters or numbers.");
                        continue;
                    }

                    break;
                } while (true);





            }



            do
            {
                Console.Write("Enter Balance: ");
                if (!Double.TryParse(Console.ReadLine(), out balance))
                {
                    Console.WriteLine(" Invalid balance format.");
                    continue;
                }

                if (balance < 0)
                {
                    Console.WriteLine(" Balance cannot be negative.");
                    continue;
                }

                break;
            } while (true);


        }

        protected void OpenV2()
        {
            // Accept Account type 
            string accountType = GetAccountType();

            // Get Account Information
            Account account = GetAccountInfo(accountType);

            // Process Account Information
            AccountsControler controller=new AccountsControler();
            controller.Open(account);

            // Dispplay Open Transcation Info
            DisplayAccountInfo(account);
        }

        private void DisplayAccountInfo(Account account)
        {
            Console.WriteLine(account);
        }

        protected Account GetAccountInfo(string accountType)
        {
            string name = "";
            string email= "";
            string phone= "";
            double balance=0;
            string pinNUmber= "";

            Account account;

            GetAccountData(ref name, ref email, ref phone, ref balance, ref pinNUmber);

            if (accountType.Equals("Savings", StringComparison.OrdinalIgnoreCase))
                account = GetSavigsAccountInfo(name,email,phone,balance,pinNUmber);
            else if (accountType.Equals("Current", StringComparison.OrdinalIgnoreCase))
                account = GetCurrentAccountInfo(name, email, phone, balance, pinNUmber);
            else

                throw new AccountNullReferenceException();
            return account;
        }

        protected Account GetCurrentAccountInfo(string name,string email,string phone,double balance,string pinNumber)
        {


            Current currentAccount = new Current();

           
            ICurrentValidator validator = (ICurrentValidator)AccountValidatorFactory.GetCurrentValidator();

            string company;
            string website;
            string regNumber;
           
                Console.WriteLine("Enter your Company Name : ");
                company = Console.ReadLine();


            do
            {
                Console.Write("Enter Website URL: ");
                website = Console.ReadLine();
                try
                {
                    if (validator.isWebSiteValid(website))
                        break;
                }
                catch (InvalidCompanyWebsiteException ex)
                {
                    Console.WriteLine(ex.Message);

                }
            } while (true);


            do
            {

                Console.Write("Enter Registration Number: ");
                regNumber = Console.ReadLine();
                try
                {
                    if (validator.IsCompanyRegistrationNumberValid(regNumber))
                        break;
                }catch(InvalidCompanyRegistrationNumberException ex)
                {
                    Console.WriteLine(ex.Message);
                }
            } while (true);


            currentAccount.Name=name;
            currentAccount.Email=email;
            currentAccount.PhoneNumber=phone;
            currentAccount.Balance=balance;
            currentAccount.CompanyName = company;
            currentAccount.Website = website;
            currentAccount.RegistrationNumber= regNumber;   

            return currentAccount;

           

        }

        protected Account GetSavigsAccountInfo(string name,string email,string  phone,double  balance,string  pinNUmber)
        {
           

            string gender="";
            DateTime dateOfBirth;
            string aadhar = "";
          
            ISavingsValidator validator =(ISavingsValidator) AccountValidatorFactory.GetSavingsValidator();


         

            //Get Savings Account Info with validations
            do
            {

                Console.Write("Enter Date of Birth (yyyy-MM-dd): ");
                dateOfBirth = DateTime.Parse(Console.ReadLine());
                try
                {
                    if (validator.IsDateOfBirthValid(dateOfBirth))
                        break;
                }catch(InvalidDateOfBirthException ex)
                {
                    Console.WriteLine(ex.Message);
                }
            } while (true);


            do
            {
                Console.Write("Enter your Gender : ");
                gender = Console.ReadLine();

                try
                {
                    if (validator.IsGenderValid(gender))
                        break;
                }catch(InvalidGenderException ex)
                {
                    Console.WriteLine(ex.Message);
                }

            } while (true);

            do
            {
                Console.Write("Enter your Aadhar Number : ");
                aadhar  = Console.ReadLine();
                try
                {

                    if (validator.IsAadharNumberValid(aadhar))
                        break;

                }
                catch (InvalidAadharException ex) {
                    Console.WriteLine(ex.Message);
                }

            } while (true);
            // Save data in the object
            Savings savingsAccount = new Savings();
            savingsAccount.Name = name;
            savingsAccount.Email = email;   
            savingsAccount.PhoneNumber = phone;
            savingsAccount.Balance = balance;
            savingsAccount.DateOfBirth = dateOfBirth;
            savingsAccount.Gender = gender;
            savingsAccount.AadharNumber = aadhar;

            return savingsAccount;


        }

        protected void GetAccountData(ref string name, ref string email, ref string phone, ref double balance, ref string pinNUmber)
        {

            IAccountValidator validator = AccountValidatorFactory.GetSavingsValidator();

            #region Get Name
            do
            {
                Console.Write("Enter Name: ");
                name = Console.ReadLine();
                try
                {
                    if (validator.IsNameValid(name))
                        break;
                }
                catch (InvalidNameException ex)
                {
                    Console.WriteLine(ex.Message);
                }
            } while (true);
            #endregion

            #region Get Phone
            do
            {
                Console.Write("Enter Phone Number: ");
                phone = Console.ReadLine();

                try
                {
                    if (validator.IsPhoneNumberValid(phone))
                        break;
                }catch(InvalidPhoneNumberException ex)
                {
                    Console.WriteLine(ex.Message);
                }

            } while (true);
            #endregion

            #region Get Email
            do
            {
                Console.Write("Enter Email: ");
                email = Console.ReadLine();
                try
                {
                    if (validator.IsEmailValid(email))
                        break;
                }catch(InvalidEmailException ex)
                {
                    Console.WriteLine(ex.Message);
                }

            } while (true);
            #endregion

            #region Get Balance
            do
            {
                Console.Write("Enter Balance: ");
                balance=double.Parse(Console.ReadLine());
                try
                {
                    if (validator.IsBalanceValid(balance))
                        break;
                }catch(InvalidBalanceException ex)
                {
                    Console.WriteLine(ex.Message);
                }

            } while (true);
            #endregion

            #region Get Pin Number
            do
            {
                Console.Write("Enter Pin Number: ");
                pinNUmber = Console.ReadLine();
                try
                {
                    if (validator.IsPinNumberValid(pinNUmber))
                        break;
                }catch(InvalidPinNumberException ex)
                {
                    Console.WriteLine(ex.Message);
                }


            } while (true);
            #endregion

        }


        protected string GetAccountType()
        {
            Console.Write("Enter the account type you wish to open - Savings Or Current : ");
            string accountType = Console.ReadLine();
            return accountType;
        }

        public void Start()
        {
            Console.WriteLine("Welcome to Globla Digital Bank");
            Console.WriteLine("How Can We help you with .. ? Please Enter your Option for the Services Shown below");
            Console.WriteLine("1. Open Account");
            Console.WriteLine("2. Close Account");
            Console.WriteLine("3. Withdraw Amount");
            Console.WriteLine("4. Transfer Amount");
            int userChoice = int.Parse(Console.ReadLine());

            switch (userChoice)
            {
                case 1:
                    OpenV2();
                    break;
                case 2:
                    Console.WriteLine("You have Selected Option 2 : Close Account");
                    break;
                case 3:
                    Console.WriteLine("You have Selected Option 3 : Withdraw Amount");
                    break;
                case 4:
                    Console.WriteLine("You have Selected Option 4 :  Transfer Amount");
                    break;
                default:
                    Console.WriteLine("Invalid Choice");
                    break;
            }




        }
    }
}

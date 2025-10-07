using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using GDB.Utilities.Validators.Exceptions;
using GDB.Utilities.Validators;
using GDB.Business.Entities.Accounts;

namespace GDB.UnitTest.AccountValidator.Test
{
    // Stub class since AccountValidator is abstract
 

    [TestClass]
    public class SavingsValidatorTest
    {
        private SavingsValidator validator;

        [TestInitialize]
        public void Setup()
        {
            validator = new SavingsValidator();
        }

        [TestMethod]
        public void IsNameValid_ShouldReturnTrue_ForValidName()
        {
            Assert.IsTrue(validator.IsNameValid("John"));
        }

        [TestMethod]
        [ExpectedException(typeof(InvalidNameException))]
        public void IsNameValid_ShouldThrow_ForTooShortName()
        {
            validator.IsNameValid("A");
        }

        [TestMethod]
        [ExpectedException(typeof(InvalidNameException))]
        public void IsNameValid_ShouldThrow_ForInvalidCharacters()
        {
            validator.IsNameValid("John123");
        }

       
        [TestMethod]
        public void IsPhoneNumberValid_ShouldReturnTrue_ForValidNumber()
        {
            Assert.IsTrue(validator.IsPhoneNumberValid("1234567890"));
        }

        [TestMethod]
        [ExpectedException(typeof(InvalidPhoneNumberException))]
        public void IsPhoneNumberValid_ShouldThrow_ForTooShort()
        {
            validator.IsPhoneNumberValid("12345");
        }

        [TestMethod]
        [ExpectedException(typeof(InvalidPhoneNumberException))]
        public void IsPhoneNumberValid_ShouldThrow_ForInvalidChars()
        {
            validator.IsPhoneNumberValid("12345678ab");
        }


        [TestMethod]
        public void IsEmailValid_ShouldReturnTrue_ForValidEmail()
        {
            Assert.IsTrue(validator.IsEmailValid("test@example.com"));
        }

        [TestMethod]
        [ExpectedException(typeof(InvalidEmailException))]
        public void IsEmailValid_ShouldThrow_ForInvalidEmail()
        {
            validator.IsEmailValid("invalid-email");
        }

       
        [TestMethod]
        public void IsPinNumberValid_ShouldReturnTrue_For6DigitPin()
        {
            Assert.IsTrue(validator.IsPinNumberValid(123456));
        }

        [TestMethod]
        [ExpectedException(typeof(InvalidPinNumberException))]
        public void IsPinNumberValid_ShouldThrow_ForTooShortPin()
        {
            validator.IsPinNumberValid(12345);
        }

    
        [TestMethod]
        public void IsOpeningBalanceValid_ShouldReturnTrue_ForValidSavingsBalance()
        {
            Assert.IsTrue(validator.IsOpeningBalanceValid(1500.00, AccountType.Savings));
        }

        [TestMethod]
        [ExpectedException(typeof(InvalidBalanceException))]
        public void IsOpeningBalanceValid_ShouldThrow_ForLowSavingsBalance()
        {
            validator.IsOpeningBalanceValid(500.00, AccountType.Savings);
        }

        [TestMethod]
        public void IsOpeningBalanceValid_ShouldReturnTrue_ForValidCurrentBalance()
        {
            Assert.IsTrue(validator.IsOpeningBalanceValid(15000.00, AccountType.Current));
        }

        [TestMethod]
        [ExpectedException(typeof(InvalidBalanceException))]
        public void IsOpeningBalanceValid_ShouldThrow_ForLowCurrentBalance()
        {
            validator.IsOpeningBalanceValid(5000.00, AccountType.Current);
        }

        // ----------- IsDateOfBirthValid Tests -------------
        [TestMethod]
        public void IsDateOfBirthValid_ShouldReturnTrue_ForPastDate()
        {
            DateTime dob = new DateTime(1990, 5, 20);
            Assert.IsTrue(validator.IsDateOfBirthValid(dob));
        }

        [TestMethod]
        [ExpectedException(typeof(InvalidDateOfBirthException))]
        public void IsDateOfBirthValid_ShouldThrow_ForFutureDate()
        {
            DateTime futureDob = DateTime.Now.AddYears(1);
            validator.IsDateOfBirthValid(futureDob);
        }

 
        [TestMethod]
        public void IsGenderValid_ShouldReturnTrue_ForMale()
        {
            Assert.IsTrue(validator.IsGenderValid("Male"));
        }

        [TestMethod]
        public void IsGenderValid_ShouldReturnTrue_ForFemale()
        {
            Assert.IsTrue(validator.IsGenderValid("Female"));
        }

        [TestMethod]
        public void IsGenderValid_ShouldReturnTrue_ForOther()
        {
            Assert.IsTrue(validator.IsGenderValid("Other"));
        }

        [TestMethod]
        [ExpectedException(typeof(InvalidGenderException))]
        public void IsGenderValid_ShouldThrow_ForInvalidGender()
        {
            validator.IsGenderValid("Unknown");
        }

       
        [TestMethod]
        public void IsAadharNumberValid_ShouldReturnTrue_ForValidAadhar()
        {
            string aadhar = "234567890123"; 
            Assert.IsTrue(validator.IsAadharNumberValid(aadhar));
        }

        [TestMethod]
        [ExpectedException(typeof(InvalidAadharNumberException))]
        public void IsAadharNumberValid_ShouldThrow_ForTooShort()
        {
            validator.IsAadharNumberValid("12345");
        }

  
    }
}


using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using GDB.Utilities.Validators;
using GDB.Utilities.Validators.Exceptions;

namespace GDB.UnitTest.GDBTest
{
    [TestClass]
    public class CurrentValidatorTests
    {
        private CurrentValidator validator;

        [TestInitialize]
        public void Setup()
        {
            validator = new CurrentValidator();
        }

        
        [TestMethod]
        public void IsCompanyRegistrationNumberValid_ShouldReturnTrue_ForValidNumber()
        {
            string regNumber = "AB12CD34"; 
            Assert.IsTrue(validator.IsCompanyRegistrationNumberValid(regNumber));
        }

        [TestMethod]
        [ExpectedException(typeof(InvalidCompanyRegistrationNumberException))]
        public void IsCompanyRegistrationNumberValid_ShouldThrow_ForTooShort()
        {
            validator.IsCompanyRegistrationNumberValid("ABC123");
        }

      

        [TestMethod]
        [ExpectedException(typeof(InvalidCompanyRegistrationNumberException))]
        public void IsCompanyRegistrationNumberValid_ShouldThrow_ForTooLong()
        {
            validator.IsCompanyRegistrationNumberValid("123456789");
        }

        
        [TestMethod]
        public void IsWebsiteValid_ShouldReturnTrue_ForValidUrl()
        {
            string website = "https://www.example.com";
            Assert.IsTrue(validator.IsWebsiteValid(website));
        }

        [TestMethod]
        public void IsWebsiteValid_ShouldReturnTrue_ForEmptyString()
        {
            string website = "";
            Assert.IsTrue(validator.IsWebsiteValid(website));
        }

        [TestMethod]
        [ExpectedException(typeof(InvalidWebsiteException))]
        public void IsWebsiteValid_ShouldThrow_ForInvalidUrl()
        {
            string website = "invalid-url";
            validator.IsWebsiteValid(website);
        }

        [TestMethod]
        public void IsWebsiteValid_ShouldReturnTrue_ForValidHttpUrl()
        {
            string website = "http://company.org";
            Assert.IsTrue(validator.IsWebsiteValid(website));
        }
    }
}


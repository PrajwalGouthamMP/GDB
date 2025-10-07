using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using GDB.Business.Entities;
using GDB.Repositories;
using GDB.Utilities.Validators.Exceptions;
using GDB.Business.Services.Accounts;

namespace GDB.UnitTest.GDBTest
{
    [TestClass]
    public class AccountServiceTests
    {
       
        private AccountService _accountService;

        [TestInitialize]
        public void Setup()
        {   

            _accountService = new AccountService();
        }

        [TestMethod]
        public void ValidateAccountNumber_Valid_ReturnsTrue() 
        {
           
            var accountNumber = "GDB1234";

            
            var result = _accountService.ValidateAccountNumber(accountNumber);

            
            Assert.IsTrue(result);
           
        }

        [TestMethod]
        [ExpectedException(typeof(InvalidAccountNumberException))]
        public void ValidateAccountNumber_Invalid_Throws()
        {
            
            var accountNumber = "ABC1234";

            
            _accountService.ValidateAccountNumber(accountNumber);
        }



    


    }
}

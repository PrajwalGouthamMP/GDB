using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GDB.Business.Entities.Accounts
{
    public class Savings: Account
    {
        #region Properties
        public DateTime DateOfBirth { get; set; }
        public string Gender { get; set; }
        public string AadharNumber { get; set; }
        #endregion

        #region Constructor
        public Savings()
        {
            
        }
        public Savings(DateTime dateOfBirth, string gender, string aadharNumber, Privilege privilege, string name, int pinNumber, double balance, string phoneNumber, string email,AccountType accountType) : base(privilege, name, pinNumber, balance, phoneNumber, email,accountType)
        {
            DateOfBirth = dateOfBirth;
            Gender = gender;
            AadharNumber = aadharNumber;
        }
        #endregion

        #region Methods
        /// <summary>
        /// returns the aadhar number
        /// </summary>
        /// <returns></returns>
        public override string GetUniqueIdentifier()
        {
            return AadharNumber;
        }
        #endregion
    }
}

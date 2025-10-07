using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GDB.Business.Entities.Accounts
{
    public class Current: Account
    {
        #region Properties
        public string CompanyName { get; set; }
        public string Website { get; set; }
        public string RegistrationNumber { get; set; }
        #endregion

        #region Constructor

        public Current()
        {
            
        }
        public Current(string companyName, string website, string registrationNumber, Privilege privilege, string name, int pinNumber, double balance, string phoneNumber, string email,AccountType accountType) : base(privilege, name, pinNumber, balance, phoneNumber, email,accountType)
        {
            CompanyName = companyName;
            Website = website;
            RegistrationNumber = registrationNumber;
        }
        #endregion

        #region Methods
        /// <summary>
        /// Returns the registration number
        /// </summary>
        /// <returns></returns>
        public override string GetUniqueIdentifier()
        {
            return RegistrationNumber;
        }
        #endregion
    }
}

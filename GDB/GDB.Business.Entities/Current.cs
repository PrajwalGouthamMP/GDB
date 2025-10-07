using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace GDB.Business.Entities
{
    public class Current:Account
    {
        #region Properties
        public string CompanyName { get; set; }

        public string Website { get; set; }

        public  string RegistrationNumber { get; set; }

        #endregion
        public Current()
        {
            
        }
        #region constructor
        public Current(int accountNumber, string name, string phoneNumber,string email,string pinNumber, bool isActive, DateTime activationDate, DateTime closedDate, Privilage privilage,string companyName,string website,string registrationNumber)
           : base(accountNumber, name, phoneNumber,email, pinNumber, isActive, activationDate, closedDate, privilage)
        {
           this.CompanyName=companyName;
            this.Website=website;
            this.RegistrationNumber=registrationNumber;
        }
        #endregion

        public override string ToString()
        {
            return base.ToString()+$"{this.CompanyName} {this.Website}";
             
        }

        public override bool Equals(object? obj)
        {
            if (obj is not Current other)
                return false;

            return this.RegistrationNumber == other.RegistrationNumber;
        }

        public override int GetHashCode()
        {
            return RegistrationNumber?.GetHashCode() ?? 0;
        }
    }
}

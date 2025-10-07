using System;
using System.Net.NetworkInformation;
using static GDB.Business.Entities.Privilage;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace GDB.Business.Entities
{
    public abstract class Account
    {


        #region Properties
        public string AccountNumber { get; set; }

        public string Name { get; set; }

        public string Email { get; set; }

        public string PhoneNumber { get; set; }

        public double Balance { get; set; }
        public string PinNumber { get; set; }

        public bool IsActive { get; set; }

        public DateTime ActivatedDate { get; set; }

        public DateTime ClosedDate { get; set; }

        public Privilage Privilage { get; set; }

        #endregion

        protected Account()
        {
            
        }

        #region Constructor
        public Account(string accountNumber, string name,string phoneNumber,string email, string pinNumber, bool isActive, DateTime activationDate, DateTime closedDate, Privilage privilage)
        {
            this.AccountNumber = accountNumber;
            this.Name = name;
            this.PhoneNumber = phoneNumber;
            this.Email = email;
            this.PinNumber = pinNumber;
            this.IsActive = isActive;
            this.ActivatedDate = activationDate;
            this.ClosedDate = closedDate;
            this.Privilage = privilage;

        }
        #endregion

        public override string ToString()
        {
            return $"{this.AccountNumber} {this.Name} {this.Email} {this.PhoneNumber} ";
        }

       
    }
}
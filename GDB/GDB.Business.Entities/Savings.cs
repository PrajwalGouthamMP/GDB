using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace GDB.Business.Entities
{
    public class Savings : Account
    {
        #region Properties
        public DateTime DateOfBirth { get; set; }
        public string Gender { get; set; }


        public string AadharNumber { get; set; }
        #endregion

        public Savings() { }
        #region Constructor
        public Savings(int accountNumber, string name, string phoneNumber, string email, string pinNumber, bool isActive, DateTime activationDate, DateTime closedDate, Privilage privilage, DateTime dateOfBirth, string gender, string aadharNumber)
            : base(accountNumber, name, phoneNumber, email, pinNumber, isActive, activationDate, closedDate, privilage)
        {
            this.DateOfBirth = dateOfBirth;
            this.Gender = gender;
            this.AadharNumber = aadharNumber;
        }
        #endregion

        public override string ToString()
        {

            return base.ToString() + $"{this.AadharNumber} {this.Gender} ";
        }
        public override bool Equals(object? obj)
        {
            if (obj is not Savings other)
                return false;

            return this.AadharNumber == other.AadharNumber;
        }

        public override int GetHashCode()
        {
            return AadharNumber?.GetHashCode() ?? 0;
        }
    }
}

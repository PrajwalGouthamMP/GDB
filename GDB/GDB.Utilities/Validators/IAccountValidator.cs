using GDB.Utilities.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace GDB.Utilities.Validators
{
    public interface IAccountValidator
    {
        public bool IsNameValid(string name);

        public bool IsEmailValid(string email);


        public bool IsPhoneNumberValid(string phone);

        public bool IsPinNumberValid(string pinNumber);


        public bool IsBalanceValid(double amount);

    }
}

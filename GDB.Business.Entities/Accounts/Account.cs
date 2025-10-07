using GDB.Business.Entities.Payees;
using System.Security.Principal;

namespace GDB.Business.Entities.Accounts
{
    public abstract class Account
    {
        #region Properties

        public int ID{ get; set; }
        public string Accountnumber { get; set; }
        public Privilege Privilege { get; set; }

        public AccountType AccountType { get; set; }
        public string Name { get; set; }
        public int PinNumber { get; set; }
        public double Balance { get; set; }
        public bool IsActive { get; set; }
        public DateTime ActivatedDate { get; set; }
        public DateTime ClosedDate { get; set; }
        public string PhoneNumber { get; set; }
        public string Email { get; set; }

        public List<Payee> Payees { get; set; }

        #endregion

        #region Constructor

        protected Account()
        {
            
        }
        public Account(Privilege privilege, string name, int pinNumber, double balance, string phoneNumber, string email,AccountType accountType)
        {
            Privilege = privilege;
            Name = name;
            PinNumber = pinNumber;
            Balance = balance;
            PhoneNumber = phoneNumber;
            Email = email;
            AccountType = accountType;
        }

        #endregion

        #region Methods
        public abstract string GetUniqueIdentifier();
        #endregion
    }
}

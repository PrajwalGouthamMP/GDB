using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GDB.Utilities.Validators
{
    public interface ISavingsValidator:IAccountValidator
    {
        public bool IsDateOfBirthValid(DateTime date);

        public bool IsGenderValid(string gender);


        public bool IsAadharNumberValid(string aadhar);
       
    }
}

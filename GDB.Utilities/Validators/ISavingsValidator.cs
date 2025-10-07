using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GDB.Utilities.Validators
{
    public interface ISavingsValidator: IAccountValidator
    {
        #region Properties
        bool IsDateOfBirthValid(DateTime date);
        bool IsGenderValid(string gender);
        bool IsAadharNumberValid(string aadharNumber);
        #endregion
    }
}

namespace GDB.Utilities.Validators
{
    public interface ICurrentValidator : IAccountValidator
    {
        #region Properties
        bool IsCompanyRegistrationNumberValid(string registrationNumber);
        bool IsWebsiteValid(string website);
        #endregion
    }
}
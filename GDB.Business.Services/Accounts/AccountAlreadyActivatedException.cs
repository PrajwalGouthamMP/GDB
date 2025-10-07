namespace GDB.Business.Services.Accounts
{
    [Serializable]
    internal class AccountAlreadyActivatedException : Exception
    {
        #region Constructor
        public AccountAlreadyActivatedException()
        {
        }

        public AccountAlreadyActivatedException(string? message) : base(message)
        {
        }

        public AccountAlreadyActivatedException(string? message, Exception? innerException) : base(message, innerException)
        {
        }
        #endregion
    }
}
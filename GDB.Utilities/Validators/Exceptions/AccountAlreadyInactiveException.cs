
namespace GDB.Utilities.Validators.Exceptions;

[Serializable]
public class AccountAlreadyInactiveException : Exception
{
    #region Constructor
    public AccountAlreadyInactiveException()
    {
    }

    public AccountAlreadyInactiveException(string? message) : base(message)
    {
    }

    public AccountAlreadyInactiveException(string? message, Exception? innerException) : base(message, innerException)
    {
    }
    #endregion
}
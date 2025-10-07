
namespace GDB.Utilities.Validators.Exceptions;

[Serializable]
public class AccountAlreadyExistsException : Exception
{
    #region Constructor
    public AccountAlreadyExistsException()
    {
    }

    public AccountAlreadyExistsException(string? message) : base(message)
    {
    }

    public AccountAlreadyExistsException(string? message, Exception? innerException) : base(message, innerException)
    {
    }
    #endregion
}
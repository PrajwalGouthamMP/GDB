
namespace GDB.Utilities.Validators.Exceptions;

[Serializable]
public class AccountNotFoundException : Exception
{
    #region Constructor
    public AccountNotFoundException()
    {
    }

    public AccountNotFoundException(string? message) : base(message)
    {
    }

    public AccountNotFoundException(string? message, Exception? innerException) : base(message, innerException)
    {
    }
    #endregion
}
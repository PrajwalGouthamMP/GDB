
namespace GDB.Utilities.Validators.Exceptions;

[Serializable]
public class PayeeIsInactiveException : Exception
{
    #region Constructor
    public PayeeIsInactiveException()
    {
    }

    public PayeeIsInactiveException(string? message) : base(message)
    {
    }

    public PayeeIsInactiveException(string? message, Exception? innerException) : base(message, innerException)
    {
    }
    #endregion
}
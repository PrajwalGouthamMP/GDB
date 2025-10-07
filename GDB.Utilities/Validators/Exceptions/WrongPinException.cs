
namespace GDB.Utilities.Validators.Exceptions;

[Serializable]
public class WrongPinException : Exception
{
    #region Constructor
    public WrongPinException()
    {
    }

    public WrongPinException(string? message) : base(message)
    {
    }

    public WrongPinException(string? message, Exception? innerException) : base(message, innerException)
    {
    }
    #endregion
}
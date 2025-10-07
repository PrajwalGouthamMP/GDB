
namespace GDB.Utilities.Validators.Exceptions;

[Serializable]
public class InvalidTransferTypeException : Exception
{
    #region Constructor
    public InvalidTransferTypeException()
    {
    }

    public InvalidTransferTypeException(string? message) : base(message)
    {
    }

    public InvalidTransferTypeException(string? message, Exception? innerException) : base(message, innerException)
    {
    }
    #endregion
}
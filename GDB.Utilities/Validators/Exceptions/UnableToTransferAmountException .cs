
namespace GDB.Utilities.Validators.Exceptions;

[Serializable]
public class UnableToTransferAmountException : Exception
{
    #region Constructor
    public UnableToTransferAmountException()
    {
    }

    public UnableToTransferAmountException(string? message) : base(message)
    {
    }

    public UnableToTransferAmountException(string? message, Exception? innerException) : base(message, innerException)
    {
    }
    #endregion
}
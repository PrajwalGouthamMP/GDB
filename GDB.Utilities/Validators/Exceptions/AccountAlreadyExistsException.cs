
namespace GDB.Utilities.Validators.Exceptions;

[Serializable]
public class InvalidPayeeSelectedException : Exception
{
    #region Constructor
    public InvalidPayeeSelectedException()
    {
    }

    public InvalidPayeeSelectedException(string? message) : base(message)
    {
    }

    public InvalidPayeeSelectedException(string? message, Exception? innerException) : base(message, innerException)
    {
    }
    #endregion
}

namespace GDB.Utilities.Validators.Exceptions;

[Serializable]
public class InternalServerErrorException : Exception
{
    #region constructor
    public InternalServerErrorException()
    {
    }

    public InternalServerErrorException(string? message) : base(message)
    {
    }

    public InternalServerErrorException(string? message, Exception? innerException) : base(message, innerException)
    {
    }
    #endregion
}

namespace GDB.Utilities.Validators.Exceptions
{
    [Serializable]
    public class InvalidAccountNumberException : Exception
    {
        #region constructor
        public InvalidAccountNumberException()
        {
        }

        public InvalidAccountNumberException(string? message) : base(message)
        {
        }

        public InvalidAccountNumberException(string? message, Exception? innerException) : base(message, innerException)
        {
        }
        #endregion

    }
}
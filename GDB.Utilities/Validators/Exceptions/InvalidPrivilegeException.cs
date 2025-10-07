
namespace GDB.UI.ConsoleApp
{
    [Serializable]
    public class InvalidPrivilegeException : Exception
    {
        #region constructor
        public InvalidPrivilegeException()
        {
        }

        public InvalidPrivilegeException(string? message) : base(message)
        {
        }

        public InvalidPrivilegeException(string? message, Exception? innerException) : base(message, innerException)
        {
        }
        #endregion

    }
}
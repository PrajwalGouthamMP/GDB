using GDB.API;

namespace GDB.UI.ConsoleApp
{
    internal class Program
    {
      
        static void Main(string[] args)
        {
         AccountUI accountUI=new AccountUI();
            //accountUI.Open();
            accountUI.Start();
        }
    }
}

using TRIPORA.Database;
using TRIPORA.Menus;
namespace TRIPORA
{
    internal class Program
    {
        static void Main(string[] args)
        {
            DatabaseHelper db = new DatabaseHelper();

            db.InitializeDatabase();

            LoginMenu loginMenu = new LoginMenu();

            loginMenu.Tampilkan();
        }
    }
}
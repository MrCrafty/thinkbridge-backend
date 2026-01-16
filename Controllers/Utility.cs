
using System.Data;
using System.Data.SQLite;
namespace BuggyCode.Controllers
{
    public class Utility
    {
        public readonly SQLiteConnection _connection;
        public Utility()
        {
            _connection = GetSQLiteConnection();
        }
        protected SQLiteConnection GetSQLiteConnection()
        {
            string db_name = "database.db"; 
            string connectionString = $"Data Source={Path.Combine(Environment.CurrentDirectory, db_name)}";
            SQLiteConnection myDatabase = new SQLiteConnection(connectionString);
            return myDatabase;
        }
    }
}

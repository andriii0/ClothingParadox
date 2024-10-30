using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace DALClassLibrary
{
    public abstract class MainDB
    {
        private const string CONNECTION_STRING = "Server=mssqlstud.fhict.local;Database=dbi531789_clothingpx;User Id=dbi531789_clothingpx;Password=1234;MultipleActiveResultSets=True;";
        private static SqlConnection? sqlConnection;

        public MainDB()
        {
            MainDB.sqlConnection = MainDB.sqlConnection ?? new SqlConnection(MainDB.CONNECTION_STRING);
        }

        protected void OpenConnection()
        {
            if (sqlConnection.State != System.Data.ConnectionState.Open)
            {
                MainDB.sqlConnection.Open();
            }
        }



        protected void CloseConnection()
        {
            MainDB.sqlConnection.Close();
        }

        protected SqlCommand GetCommand(string sqlQuerry)
        {
            return new SqlCommand(sqlQuerry, MainDB.sqlConnection);
        }
    }
}

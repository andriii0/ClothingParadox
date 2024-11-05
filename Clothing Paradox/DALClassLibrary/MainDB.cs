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
        private const string CONNECTION_STRING = "Server=mssqlstud.fhict.local;Database=dbi531789_clothingpx;User Id=dbi531789_clothingpx;Password=1234;MultipleActiveResultSets=True;Connection Timeout=5;";
        private static SqlConnection? sqlConnection;
        private static int openedConnections = 0;

        public MainDB()
        {
            MainDB.sqlConnection = MainDB.sqlConnection ?? new SqlConnection(MainDB.CONNECTION_STRING);
        }

        protected void OpenConnection()
        {
            try
            {
                MainDB.openedConnections++;
                if (MainDB.openedConnections == 1)
                    MainDB.sqlConnection.Open();
            }
            catch (SqlException ex)
            {

                if (ex.Number == 53) // Even tho it says error number is 40, in reality it is 53
                {
                    throw new InvalidOperationException("Could not connect to DB. Check connection to VPN", ex);
                }
                else
                {
                    throw ex;
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        protected void CloseConnection()
        {
            if (MainDB.openedConnections > 0)
                MainDB.openedConnections--;
            if (MainDB.openedConnections == 0)
                MainDB.sqlConnection.Close();
        }

        protected SqlCommand GetCommand(string sqlQuerry)
        {
            return new SqlCommand(sqlQuerry, MainDB.sqlConnection);
        }
    }
}

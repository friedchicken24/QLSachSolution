using System.Data.SqlClient;
using System.Configuration;

public class DBConnection
{
    protected SqlConnection _conn;

    public DBConnection()
    {
        string connectionString = ConfigurationManager.ConnectionStrings["QLSachConnectionString"].ConnectionString;
        _conn = new SqlConnection(connectionString);
    }
}
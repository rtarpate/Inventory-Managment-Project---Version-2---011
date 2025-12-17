using Microsoft.Data.SqlClient;

namespace Inventory_Managment_Project___Version_2___001
{
    public static class DataBase
    {
        private static readonly string connectionString =
            "Server=localhost\\SQLEXPRESS;Database=InventoryManagementDB;Trusted_Connection=True;TrustServerCertificate=True;";

        public static SqlConnection GetConnection()
        {
            return new SqlConnection(connectionString);
        }
    }
}

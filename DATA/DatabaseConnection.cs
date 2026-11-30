using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace LAN_Department_Hub.DATA
{
    public class DatabaseConnection
    
    {
            private readonly IConfiguration _configuration;

            public DatabaseConnection(IConfiguration configuration)
            {
                _configuration = configuration;
            }

            public SqlConnection GetConnection()
            {
                string connectionString =
                    _configuration.GetConnectionString("DefaultConnection")!;

                return new SqlConnection(connectionString);
            }
        }
    }


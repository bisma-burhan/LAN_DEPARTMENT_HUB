
using LAN_Department_Hub.DATA;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace LAN_Department_Hub.Pages
{
    public class DatabaseTestModel : PageModel
    {
        private readonly DatabaseConnection _databaseConnection;

        public string Message { get; set; } = "";

        public DatabaseTestModel(DatabaseConnection databaseConnection)
        {
            _databaseConnection = databaseConnection;
        }

        public async Task OnGetAsync()
        {
            try
            {
                using var connection = _databaseConnection.GetConnection();

                await connection.OpenAsync();

                Message = "Database Connected Successfully!";
            }
            catch (Exception ex)
            {
                Message = "Connection Failed: " + ex.Message;
            }
        }
    }
}

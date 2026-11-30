
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Authorization;

namespace LAN_Department_Hub.Pages
{
    [Authorize(Roles = "Student")]
    public class StudentDashboardModel : PageModel
    {
        public void OnGet()
        {
        }
    }
}


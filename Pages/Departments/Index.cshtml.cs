
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Authorization;
using LAN_Department_Hub.DATA;
using LAN_Department_Hub.MODELS;
namespace LAN_Department_Hub.Pages.Departments
{
    [Authorize]
    public class IndexModel : PageModel
    {
        private readonly DepartmentRepository _departmentRepository;

        public IndexModel(DepartmentRepository departmentRepository)
        {
            _departmentRepository = departmentRepository;
        }

        public List<Department> Departments { get; set; }
            = new List<Department>();

        public async Task OnGetAsync()
        {
            Departments = await _departmentRepository.GetAllAsync();
        }
    }
}

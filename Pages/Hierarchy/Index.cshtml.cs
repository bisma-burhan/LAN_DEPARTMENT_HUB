
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Authorization;
using LAN_Department_Hub.DATA;
using LAN_Department_Hub.MODELS;

namespace LAN_Department_Hub.Pages.Hierarchy
{
    [Authorize]
    public class IndexModel : PageModel
    {
        private readonly DepartmentRepository _departmentRepository;
        private readonly ProgramRepository _programRepository;
        private readonly BatchRepository _batchRepository;
        private readonly SectionRepository _sectionRepository;

        public IndexModel(
            DepartmentRepository departmentRepository,
            ProgramRepository programRepository,
            BatchRepository batchRepository,
            SectionRepository sectionRepository)
        {
            _departmentRepository = departmentRepository;
            _programRepository = programRepository;
            _batchRepository = batchRepository;
            _sectionRepository = sectionRepository;
        }

        public List<Department> Departments { get; set; }
            = new List<Department>();

        public List<AcademicProgram> Programs { get; set; }
            = new List<AcademicProgram>();

        public List<Batch> Batches { get; set; }
            = new List<Batch>();

        public List<Section> Sections { get; set; }
            = new List<Section>();

        public async Task OnGetAsync()
        {
            Departments = await _departmentRepository.GetAllAsync();
            Programs = await _programRepository.GetAllAsync();
            Batches = await _batchRepository.GetAllAsync();
            Sections = await _sectionRepository.GetAllAsync();
        }
    }
}

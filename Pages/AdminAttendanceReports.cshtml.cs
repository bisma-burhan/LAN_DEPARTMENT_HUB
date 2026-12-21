
using LAN_Department_Hub.DATA;
using LAN_Department_Hub.MODELS;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace LAN_Department_Hub.Pages
{
    [Authorize(Roles = "Admin")]
    public class AdminAttendanceReportsModel : PageModel
    {
        private readonly AttendanceRepository _attendanceRepository;

        public AdminAttendanceReportsModel(
            AttendanceRepository attendanceRepository)
        {
            _attendanceRepository = attendanceRepository;
        }

        // All attendance reports
        public List<AdminAttendanceReport> AttendanceReports
        {
            get;
            set;
        } = new List<AdminAttendanceReport>();

        // Dashboard summary
        public int TotalSessions { get; set; }

        public int TotalStudents { get; set; }

        public int TotalPresent { get; set; }

        public int TotalAbsent { get; set; }

        public decimal OverallAttendancePercentage { get; set; }

        // Load attendance reports
        public async Task OnGetAsync()
        {
            AttendanceReports =
                await _attendanceRepository.GetAdminAttendanceReportsAsync();

            // Total sessions
            TotalSessions = AttendanceReports.Count;

            // Calculate summary
            TotalStudents = AttendanceReports.Sum(x => x.TotalStudents);

            TotalPresent = AttendanceReports.Sum(x => x.PresentCount);

            TotalAbsent = AttendanceReports.Sum(x => x.AbsentCount);

            // Overall attendance percentage
            if (TotalStudents > 0)
            {
                OverallAttendancePercentage =
                    Math.Round(
                        (decimal)TotalPresent / TotalStudents * 100,
                        2
                    );
            }
            else
            {
                OverallAttendancePercentage = 0;
            }
        }
    }
}

using LAN_Department_Hub.DATA;
using LAN_Department_Hub.MODELS;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace LAN_Department_Hub.Pages
{
    [Authorize(Roles = "Student")]
    public class StudentAttendanceModel : PageModel
    {
        private readonly AttendanceRepository _attendanceRepository;

        public StudentAttendanceModel(
            AttendanceRepository attendanceRepository)
        {
            _attendanceRepository = attendanceRepository;
        }

        public List<StudentAttendanceView> AttendanceSummary { get; set; }
            = new();

        public List<StudentAttendanceRecordView> AttendanceRecords { get; set; }
            = new();

        public async Task OnGetAsync()
        {
            string? studentIdValue =
                User.FindFirst("StudentId")?.Value;

            if (!int.TryParse(studentIdValue, out int studentId)
                || studentId <= 0)
            {
                return;
            }

            AttendanceSummary =
                await _attendanceRepository
                    .GetStudentAttendanceSummaryAsync(studentId);

            AttendanceRecords =
                await _attendanceRepository
                    .GetStudentAttendanceRecordsAsync(studentId);
        }
    }
}

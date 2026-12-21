
using LAN_Department_Hub.DATA;
using LAN_Department_Hub.MODELS;
using LAN_Department_Hub.SERVICES;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace LAN_Department_Hub.Pages
{
    [Authorize(Roles = "Teacher")]
    public class TeacherAttendanceModel : PageModel
    {
        private readonly AttendanceRepository _attendanceRepository;
        private readonly TeacherCourseService _teacherCourseService;

        public TeacherAttendanceModel(
            AttendanceRepository attendanceRepository,
            TeacherCourseService teacherCourseService)
        {
            _attendanceRepository = attendanceRepository;
            _teacherCourseService = teacherCourseService;
        }

        public List<TeacherCourse> AssignedCourses { get; set; } = new();

        public List<AttendanceRecord> AttendanceStudents { get; set; } = new();

        // Attendance History
        public List<AttendanceSession> AttendanceHistory { get; set; } = new();

        public int SelectedTeacherCourseId { get; set; }

        public int AttendanceSessionId { get; set; }

        public string Message { get; set; } = string.Empty;

        private int GetLoggedInTeacherId()
        {
            string? teacherIdValue = User.FindFirst("TeacherId")?.Value;

            return int.TryParse(teacherIdValue, out int teacherId)
                ? teacherId
                : 0;
        }

        // LOAD ATTENDANCE PAGE AND HISTORY
        public async Task OnGetAsync(
            int? teacherCourseId,
            int? attendanceSessionId)
        {
            int teacherId = GetLoggedInTeacherId();

            AssignedCourses =
                await _teacherCourseService.GetByTeacherIdAsync(teacherId);

            // Load teacher attendance history
            AttendanceHistory =
                await _attendanceRepository.GetSessionsByTeacherIdAsync(teacherId);

            if (teacherCourseId.HasValue)
            {
                var assignedCourse = AssignedCourses.FirstOrDefault(
                    c => c.TeacherCourseId == teacherCourseId.Value);

                if (assignedCourse != null)
                {
                    SelectedTeacherCourseId = assignedCourse.TeacherCourseId;
                }
            }

            if (attendanceSessionId.HasValue)
            {
                AttendanceSessionId = attendanceSessionId.Value;

                AttendanceStudents =
                    await _attendanceRepository.GetStudentsForAttendanceAsync(
                        AttendanceSessionId, teacherId);
            }
        }

        // START ATTENDANCE SESSION
        public async Task<IActionResult> OnPostStartSessionAsync(
            int teacherCourseId)
        {
            int teacherId = GetLoggedInTeacherId();

            var assignedCourse =
                await _teacherCourseService.GetByTeacherIdAsync(teacherId);

            if (!assignedCourse.Any(c =>
                c.TeacherCourseId == teacherCourseId))
            {
                return Forbid();
            }

            int sessionId = await _attendanceRepository.StartSessionAsync(
                teacherCourseId, teacherId);

            return RedirectToPage("/TeacherAttendance",
                new
                {
                    teacherCourseId,
                    attendanceSessionId = sessionId
                });
        }

        // SAVE STUDENT ATTENDANCE
        public async Task<IActionResult> OnPostSaveAttendanceAsync(
            int attendanceSessionId,
            List<AttendanceRecord> attendanceStudents)
        {
            int teacherId = GetLoggedInTeacherId();

            if (teacherId <= 0)
                return Forbid();

            foreach (var student in attendanceStudents)
            {
                await _attendanceRepository.SaveAttendanceAsync(
                    attendanceSessionId,
                    student.StudentId,
                    student.Status,
                    teacherId);
            }

            return RedirectToPage("/TeacherAttendance",
                new { attendanceSessionId });
        }
    }
}


using LAN_Department_Hub.DATA;
using LAN_Department_Hub.MODELS;

namespace LAN_Department_Hub.SERVICES
{
    public class TeacherCourseService
    {
        private readonly TeacherCourseRepository _repository;

        public TeacherCourseService(TeacherCourseRepository repository)
        {
            _repository = repository;
        }

        // GET ALL TEACHER COURSE ASSIGNMENTS
        public async Task<List<TeacherCourse>> GetAllAsync()
        {
            return await _repository.GetAllAsync();
        }

        // GET ASSIGNMENTS FOR ONE TEACHER
        public async Task<List<TeacherCourse>> GetByTeacherIdAsync(int teacherId)
        {
            if (teacherId <= 0)
                return new List<TeacherCourse>();

            return await _repository.GetByTeacherIdAsync(teacherId);
        }

        // GET STUDENTS FOR ASSIGNED COURSE
        public async Task<List<Student>> GetStudentsForAssignmentAsync(
            int teacherCourseId, int teacherId)
        {
            if (teacherCourseId <= 0 || teacherId <= 0)
                return new List<Student>();

            return await _repository.GetStudentsForAssignmentAsync(
                teacherCourseId, teacherId);
        }

        // ADD TEACHER COURSE ASSIGNMENT
        public async Task<bool> AddAsync(TeacherCourse assignment)
        {
            if (assignment == null)
                return false;

            if (assignment.TeacherId <= 0 ||
                assignment.BatchCourseId <= 0)
                return false;

            return await _repository.AddAsync(assignment);
        }

        // DELETE TEACHER COURSE ASSIGNMENT
        public async Task<bool> DeleteAsync(int teacherCourseId)
        {
            if (teacherCourseId <= 0)
                return false;

            return await _repository.DeleteAsync(teacherCourseId);
        }
    }
}

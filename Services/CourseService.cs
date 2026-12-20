
using LAN_Department_Hub.DATA;
using LAN_Department_Hub.MODELS;

namespace LAN_Department_Hub.SERVICES
{
    public class CourseService
    {
        private readonly CourseRepository _courseRepository;

        public CourseService(CourseRepository courseRepository)
        {
            _courseRepository = courseRepository;
        }

        // GET ALL COURSES
        public async Task<List<Course>> GetAllAsync()
        {
            return await _courseRepository.GetAllAsync();
        }

        // GET ACTIVE COURSES FOR STUDENTS
        public async Task<List<Course>> GetActiveCoursesAsync()
        {
            return await _courseRepository.GetActiveCoursesAsync();
        }

        // GET COURSE BY ID
        public async Task<Course?> GetByIdAsync(int courseId)
        {
            if (courseId <= 0)
                return null;

            return await _courseRepository.GetByIdAsync(courseId);
        }

        // ADD COURSE
        public async Task<bool> AddAsync(Course course)
        {
            if (course == null)
                return false;

            if (course.ProgramId <= 0)
                return false;

            if (string.IsNullOrWhiteSpace(course.CourseCode))
                return false;

            if (string.IsNullOrWhiteSpace(course.CourseName))
                return false;

            if (course.CreditHours <= 0)
                return false;

            return await _courseRepository.AddAsync(course);
        }

        // UPDATE COURSE
        public async Task<bool> UpdateAsync(Course course)
        {
            if (course == null)
                return false;

            if (course.CourseId <= 0)
                return false;

            if (course.ProgramId <= 0)
                return false;

            if (string.IsNullOrWhiteSpace(course.CourseCode))
                return false;

            if (string.IsNullOrWhiteSpace(course.CourseName))
                return false;

            if (course.CreditHours <= 0)
                return false;

            return await _courseRepository.UpdateAsync(course);
        }

        // DELETE COURSE
        public async Task<bool> DeleteAsync(int courseId)
        {
            if (courseId <= 0)
                return false;

            return await _courseRepository.DeleteAsync(courseId);
        }
    }
}

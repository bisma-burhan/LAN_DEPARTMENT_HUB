
using LAN_Department_Hub.DATA;
using LAN_Department_Hub.MODELS;

namespace LAN_Department_Hub.SERVICES
{
    public class BatchCourseService
    {
        private readonly BatchCourseRepository _repository;

        public BatchCourseService(BatchCourseRepository repository)
        {
            _repository = repository;
        }

        // GET ALL BATCH COURSE ASSIGNMENTS
        public async Task<List<BatchCourse>> GetAllAsync()
        {
            return await _repository.GetAllAsync();
        }

        // ASSIGN COURSE TO BATCH AND SEMESTER
        public async Task<bool> AddAsync(BatchCourse batchCourse)
        {
            if (batchCourse == null)
                return false;

            if (batchCourse.BatchId <= 0)
                return false;

            if (batchCourse.CourseId <= 0)
                return false;

            if (batchCourse.SemesterNumber < 1 ||
                batchCourse.SemesterNumber > 8)
                return false;

            return await _repository.AddAsync(batchCourse);
        }

        // GET AVAILABLE COURSES FOR A STUDENT
        public async Task<List<Course>> GetCoursesForStudentAsync(int studentId)
        {
            if (studentId <= 0)
                return new List<Course>();

            return await _repository.GetCoursesForStudentAsync(studentId);
        }
    }
}

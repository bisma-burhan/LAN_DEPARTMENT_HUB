
using LAN_Department_Hub.DATA;
using LAN_Department_Hub.MODELS;

namespace LAN_Department_Hub.SERVICES
{
    public class EnrollmentService
    {
        private readonly EnrollmentRepository _enrollmentRepository;

        public EnrollmentService(EnrollmentRepository enrollmentRepository)
        {
            _enrollmentRepository = enrollmentRepository;
        }

        // GET ALL ENROLLMENTS
        public async Task<List<Enrollment>> GetAllAsync()
        {
            return await _enrollmentRepository.GetAllAsync();
        }

        // GET ENROLLMENT BY ID
        public async Task<Enrollment?> GetByIdAsync(int enrollmentId)
        {
            if (enrollmentId <= 0)
                return null;

            return await _enrollmentRepository.GetByIdAsync(enrollmentId);
        }

        // GET ENROLLMENTS OF A PARTICULAR STUDENT
        public async Task<List<Enrollment>> GetByStudentIdAsync(int studentId)
        {
            if (studentId <= 0)
                return new List<Enrollment>();

            return await _enrollmentRepository.GetByStudentIdAsync(studentId);
        }

        // ADD ENROLLMENT
        public async Task<bool> AddAsync(Enrollment enrollment)
        {
            if (enrollment == null)
                return false;

            if (enrollment.StudentId <= 0)
                return false;

            if (enrollment.CourseId <= 0)
                return false;

            if (!IsValidStatus(enrollment.Status))
                return false;

            return await _enrollmentRepository.AddAsync(enrollment);
        }

        // UPDATE ENROLLMENT
        public async Task<bool> UpdateAsync(Enrollment enrollment)
        {
            if (enrollment == null)
                return false;

            if (enrollment.EnrollmentId <= 0)
                return false;

            if (enrollment.StudentId <= 0)
                return false;

            if (enrollment.CourseId <= 0)
                return false;

            if (!IsValidStatus(enrollment.Status))
                return false;

            return await _enrollmentRepository.UpdateAsync(enrollment);
        }

        // DELETE ENROLLMENT
        public async Task<bool> DeleteAsync(int enrollmentId)
        {
            if (enrollmentId <= 0)
                return false;

            return await _enrollmentRepository.DeleteAsync(enrollmentId);
        }

        // VALIDATE ENROLLMENT STATUS
        private bool IsValidStatus(string? status)
        {
            return status == "Enrolled" ||
                   status == "Pending" ||
                   status == "Dropped" ||
                   status == "Completed";
        }
    }
}

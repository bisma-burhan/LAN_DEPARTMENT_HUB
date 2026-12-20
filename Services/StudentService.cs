
using LAN_Department_Hub.DATA;
using LAN_Department_Hub.MODELS;

namespace LAN_Department_Hub.SERVICES
{
    public class StudentService
    {
        private readonly StudentRepository _studentRepository;

        // CONSTRUCTOR: INJECT STUDENT REPOSITORY
        public StudentService(StudentRepository studentRepository)
        {
            _studentRepository = studentRepository;
        }

        // GET ALL STUDENTS
        public async Task<List<Student>> GetAllAsync()
        {
            return await _studentRepository.GetAllAsync();
        }

        // GET STUDENT BY ID
        public async Task<Student?> GetByIdAsync(int studentId)
        {
            if (studentId <= 0)
                return null;

            return await _studentRepository.GetByIdAsync(studentId);
        }

        // ADD STUDENT
        public async Task<bool> AddAsync(Student student)
        {
            if (student == null)
                return false;

            if (string.IsNullOrWhiteSpace(student.RollNumber))
                return false;

            if (string.IsNullOrWhiteSpace(student.StudentName))
                return false;

            if (student.BatchId <= 0 || student.SectionId <= 0)
                return false;

            return await _studentRepository.AddAsync(student);
        }

        // UPDATE STUDENT
        public async Task<bool> UpdateAsync(Student student)
        {
            if (student == null)
                return false;

            if (student.StudentId <= 0)
                return false;

            if (string.IsNullOrWhiteSpace(student.RollNumber))
                return false;

            if (string.IsNullOrWhiteSpace(student.StudentName))
                return false;

            if (student.BatchId <= 0 || student.SectionId <= 0)
                return false;

            return await _studentRepository.UpdateAsync(student);
        }

        // DELETE STUDENT
        public async Task<bool> DeleteAsync(int studentId)
        {
            if (studentId <= 0)
                return false;

            return await _studentRepository.DeleteAsync(studentId);
        }
    }
}

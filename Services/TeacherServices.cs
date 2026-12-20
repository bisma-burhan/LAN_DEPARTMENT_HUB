
using LAN_Department_Hub.DATA;
using LAN_Department_Hub.MODELS;

namespace LAN_Department_Hub.SERVICES
{
    public class TeacherService
    {
        private readonly TeacherRepository _teacherRepository;

        public TeacherService(TeacherRepository teacherRepository)
        {
            _teacherRepository = teacherRepository;
        }

        // GET ALL TEACHERS
        public async Task<List<Teacher>> GetAllAsync()
        {
            return await _teacherRepository.GetAllAsync();
        }

        // GET TEACHER BY ID
        public async Task<Teacher?> GetByIdAsync(int teacherId)
        {
            if (teacherId <= 0)
                return null;

            return await _teacherRepository.GetByIdAsync(teacherId);
        }

        // ADD TEACHER
        public async Task<bool> AddAsync(Teacher teacher)
        {
            if (teacher == null)
                return false;

            if (string.IsNullOrWhiteSpace(teacher.EmployeeNumber))
                return false;

            if (string.IsNullOrWhiteSpace(teacher.TeacherName))
                return false;

            return await _teacherRepository.AddAsync(teacher);
        }

        // UPDATE TEACHER
        public async Task<bool> UpdateAsync(Teacher teacher)
        {
            if (teacher == null)
                return false;

            if (teacher.TeacherId <= 0)
                return false;

            if (string.IsNullOrWhiteSpace(teacher.EmployeeNumber))
                return false;

            if (string.IsNullOrWhiteSpace(teacher.TeacherName))
                return false;

            return await _teacherRepository.UpdateAsync(teacher);
        }

        // DELETE TEACHER
        public async Task<bool> DeleteAsync(int teacherId)
        {
            if (teacherId <= 0)
                return false;

            return await _teacherRepository.DeleteAsync(teacherId);
        }
    }
}

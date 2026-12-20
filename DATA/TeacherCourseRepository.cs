
using LAN_Department_Hub.MODELS;
using Microsoft.Data.SqlClient;

namespace LAN_Department_Hub.DATA
{
    public class TeacherCourseRepository
    {
        private readonly DatabaseConnection _database;

        public TeacherCourseRepository(DatabaseConnection database)
        {
            _database = database;
        }

        // GET ALL TEACHER COURSE ASSIGNMENTS
        public async Task<List<TeacherCourse>> GetAllAsync()
        {
            List<TeacherCourse> assignments = new();

            using (SqlConnection connection = _database.GetConnection())
            {
                await connection.OpenAsync();

                string query = @"
                    SELECT
                        tc.TeacherCourseId,
                        tc.TeacherId,
                        tc.BatchCourseId,
                        t.TeacherName,
                        t.EmployeeNumber,
                        b.BatchName,
                        c.CourseName,
                        c.CourseCode,
                        bc.SemesterNumber
                    FROM TeacherCourses tc
                    INNER JOIN Teachers t ON tc.TeacherId = t.TeacherId
                    INNER JOIN BatchCourses bc ON tc.BatchCourseId = bc.BatchCourseId
                    INNER JOIN Batches b ON bc.BatchId = b.BatchId
                    INNER JOIN Courses c ON bc.CourseId = c.CourseId
                    ORDER BY t.TeacherName, b.BatchName";

                using (SqlCommand command = new SqlCommand(query, connection))
                using (SqlDataReader reader = await command.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        assignments.Add(new TeacherCourse
                        {
                            TeacherCourseId = Convert.ToInt32(reader["TeacherCourseId"]),
                            TeacherId = Convert.ToInt32(reader["TeacherId"]),
                            BatchCourseId = Convert.ToInt32(reader["BatchCourseId"]),
                            TeacherName = reader["TeacherName"].ToString()!,
                            EmployeeNumber = reader["EmployeeNumber"].ToString()!,
                            BatchName = reader["BatchName"].ToString()!,
                            CourseName = reader["CourseName"].ToString()!,
                            CourseCode = reader["CourseCode"].ToString()!,
                            SemesterNumber = Convert.ToInt32(reader["SemesterNumber"])
                        });
                    }
                }
            }

            return assignments;
        }

        // GET COURSES ASSIGNED TO ONE TEACHER
        public async Task<List<TeacherCourse>> GetByTeacherIdAsync(int teacherId)
        {
            List<TeacherCourse> assignments = new();

            using (SqlConnection connection = _database.GetConnection())
            {
                await connection.OpenAsync();

                string query = @"
                    SELECT
                        tc.TeacherCourseId,
                        tc.TeacherId,
                        tc.BatchCourseId,
                        t.TeacherName,
                        t.EmployeeNumber,
                        b.BatchName,
                        c.CourseName,
                        c.CourseCode,
                        bc.SemesterNumber
                    FROM TeacherCourses tc
                    INNER JOIN Teachers t ON tc.TeacherId = t.TeacherId
                    INNER JOIN BatchCourses bc ON tc.BatchCourseId = bc.BatchCourseId
                    INNER JOIN Batches b ON bc.BatchId = b.BatchId
                    INNER JOIN Courses c ON bc.CourseId = c.CourseId
                    WHERE tc.TeacherId = @TeacherId
                    ORDER BY bc.SemesterNumber, c.CourseName";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@TeacherId", teacherId);

                    using (SqlDataReader reader = await command.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            assignments.Add(new TeacherCourse
                            {
                                TeacherCourseId = Convert.ToInt32(reader["TeacherCourseId"]),
                                TeacherId = Convert.ToInt32(reader["TeacherId"]),
                                BatchCourseId = Convert.ToInt32(reader["BatchCourseId"]),
                                TeacherName = reader["TeacherName"].ToString()!,
                                EmployeeNumber = reader["EmployeeNumber"].ToString()!,
                                BatchName = reader["BatchName"].ToString()!,
                                CourseName = reader["CourseName"].ToString()!,
                                CourseCode = reader["CourseCode"].ToString()!,
                                SemesterNumber = Convert.ToInt32(reader["SemesterNumber"])
                            });
                        }
                    }
                }
            }

            return assignments;
        }

        // GET STUDENTS ENROLLED IN A TEACHER'S ASSIGNED COURSE
        public async Task<List<Student>> GetStudentsForAssignmentAsync(
            int teacherCourseId, int teacherId)
        {
            List<Student> students = new();

            using (SqlConnection connection = _database.GetConnection())
            {
                await connection.OpenAsync();

                string query = @"
                    SELECT DISTINCT
                        s.StudentId,
                        s.RollNumber,
                        s.StudentName,
                        s.Email,
                        s.Phone,
                        s.BatchId,
                        s.SectionId,
                        s.IsActive,
                        s.CurrentSemester
                    FROM TeacherCourses tc
                    INNER JOIN BatchCourses bc
                        ON tc.BatchCourseId = bc.BatchCourseId
                    INNER JOIN Enrollments e
                        ON e.CourseId = bc.CourseId
                    INNER JOIN Students s
                        ON s.StudentId = e.StudentId
                        AND s.BatchId = bc.BatchId
                    WHERE tc.TeacherCourseId = @TeacherCourseId
                        AND tc.TeacherId = @TeacherId
                        AND e.Status = 'Enrolled'
                    ORDER BY s.StudentName";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@TeacherCourseId", teacherCourseId);
                    command.Parameters.AddWithValue("@TeacherId", teacherId);

                    using (SqlDataReader reader = await command.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            students.Add(new Student
                            {
                                StudentId = Convert.ToInt32(reader["StudentId"]),
                                RollNumber = reader["RollNumber"].ToString()!,
                                StudentName = reader["StudentName"].ToString()!,
                                Email = reader["Email"] == DBNull.Value
                                    ? null : reader["Email"].ToString(),
                                Phone = reader["Phone"] == DBNull.Value
                                    ? null : reader["Phone"].ToString(),
                                BatchId = Convert.ToInt32(reader["BatchId"]),
                                SectionId = Convert.ToInt32(reader["SectionId"]),
                                IsActive = Convert.ToBoolean(reader["IsActive"]),
                                CurrentSemester = Convert.ToInt32(reader["CurrentSemester"])
                            });
                        }
                    }
                }
            }

            return students;
        }

        // ADD TEACHER COURSE ASSIGNMENT
        public async Task<bool> AddAsync(TeacherCourse assignment)
        {
            using (SqlConnection connection = _database.GetConnection())
            {
                await connection.OpenAsync();

                string query = @"
                    INSERT INTO TeacherCourses (TeacherId, BatchCourseId)
                    VALUES (@TeacherId, @BatchCourseId)";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@TeacherId", assignment.TeacherId);
                    command.Parameters.AddWithValue("@BatchCourseId", assignment.BatchCourseId);

                    return await command.ExecuteNonQueryAsync() > 0;
                }
            }
        }

        // DELETE TEACHER COURSE ASSIGNMENT
        public async Task<bool> DeleteAsync(int teacherCourseId)
        {
            using (SqlConnection connection = _database.GetConnection())
            {
                await connection.OpenAsync();

                string query = @"
                    DELETE FROM TeacherCourses
                    WHERE TeacherCourseId = @TeacherCourseId";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@TeacherCourseId", teacherCourseId);

                    return await command.ExecuteNonQueryAsync() > 0;
                }
            }
        }
    }
}

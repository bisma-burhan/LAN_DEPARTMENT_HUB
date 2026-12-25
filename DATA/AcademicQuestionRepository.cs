
using LAN_Department_Hub.MODELS;
using Microsoft.Data.SqlClient;

namespace LAN_Department_Hub.DATA
{
    public class AcademicQuestionRepository
    {
        private readonly DatabaseConnection _database;

        public AcademicQuestionRepository(DatabaseConnection database)
        {
            _database = database;
        }

        // Add a new academic question
        public async Task<bool> AddQuestionAsync(AcademicQuestion question)
        {
            using SqlConnection connection = _database.GetConnection();

            string query = @"
                INSERT INTO AcademicQuestions
                (
                    StudentId,
                    TeacherCourseId,
                    QuestionTitle,
                    QuestionText
                )
                VALUES
                (
                    @StudentId,
                    @TeacherCourseId,
                    @QuestionTitle,
                    @QuestionText
                )";

            using SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue(
                "@StudentId", question.StudentId);

            command.Parameters.AddWithValue(
                "@TeacherCourseId", question.TeacherCourseId);

            command.Parameters.AddWithValue(
                "@QuestionTitle", question.QuestionTitle);

            command.Parameters.AddWithValue(
                "@QuestionText", question.QuestionText);

            await connection.OpenAsync();

            return await command.ExecuteNonQueryAsync() > 0;
        }

        // Get all active academic questions
        public async Task<List<AcademicQuestion>> GetAllQuestionsAsync()
        {
            List<AcademicQuestion> questions = new();

            using SqlConnection connection = _database.GetConnection();

            string query = @"
                SELECT
                    aq.AcademicQuestionId,
                    aq.StudentId,
                    aq.TeacherCourseId,
                    aq.QuestionTitle,
                    aq.QuestionText,
                    aq.PostedAt,
                    aq.IsActive,
                    s.StudentName,
                    c.CourseName
                FROM AcademicQuestions aq
                INNER JOIN Students s
                    ON aq.StudentId = s.StudentId
                INNER JOIN TeacherCourses tc
                    ON aq.TeacherCourseId = tc.TeacherCourseId
                INNER JOIN BatchCourses bc
                    ON tc.BatchCourseId = bc.BatchCourseId
                INNER JOIN Courses c
                    ON bc.CourseId = c.CourseId
                WHERE aq.IsActive = 1
                ORDER BY aq.PostedAt DESC";

            using SqlCommand command = new SqlCommand(query, connection);

            await connection.OpenAsync();

            using SqlDataReader reader =
                await command.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                questions.Add(new AcademicQuestion
                {
                    AcademicQuestionId = reader.GetInt32(0),
                    StudentId = reader.GetInt32(1),
                    TeacherCourseId = reader.GetInt32(2),
                    QuestionTitle = reader.GetString(3),
                    QuestionText = reader.GetString(4),
                    PostedAt = reader.GetDateTime(5),
                    IsActive = reader.GetBoolean(6),
                    StudentName = reader.GetString(7),
                    CourseName = reader.GetString(8)
                });
            }

            return questions;
        }

        // Get academic questions for a particular teacher
        public async Task<List<AcademicQuestion>> GetQuestionsForTeacherAsync(
            int teacherId)
        {
            List<AcademicQuestion> questions = new();

            using SqlConnection connection = _database.GetConnection();

            string query = @"
        SELECT
            q.AcademicQuestionId,
            q.StudentId,
            q.TeacherCourseId,
            q.QuestionTitle,
            q.QuestionText,
            q.PostedAt,
            q.IsActive,
            s.StudentName,
            c.CourseName
        FROM AcademicQuestions q
        INNER JOIN Students s
            ON q.StudentId = s.StudentId
        INNER JOIN TeacherCourses tc
            ON q.TeacherCourseId = tc.TeacherCourseId
        INNER JOIN BatchCourses bc
            ON tc.BatchCourseId = bc.BatchCourseId
        INNER JOIN Courses c
            ON bc.CourseId = c.CourseId
        WHERE tc.TeacherId = @TeacherId
          AND q.IsActive = 1
        ORDER BY q.PostedAt DESC";

            using SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@TeacherId", teacherId);

            await connection.OpenAsync();

            using SqlDataReader reader = await command.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                questions.Add(new AcademicQuestion
                {
                    AcademicQuestionId = reader.GetInt32(0),
                    StudentId = reader.GetInt32(1),
                    TeacherCourseId = reader.GetInt32(2),
                    QuestionTitle = reader.GetString(3),
                    QuestionText = reader.GetString(4),
                    PostedAt = reader.GetDateTime(5),
                    IsActive = reader.GetBoolean(6),
                    StudentName = reader.GetString(7),
                    CourseName = reader.GetString(8)
                });
            }

            return questions;
        }





        // Get courses available to a student
        public async Task<List<TeacherCourse>> GetStudentCoursesAsync(
            int studentId)
        {
            List<TeacherCourse> courses = new();

            using SqlConnection connection = _database.GetConnection();

            string query = @"
                SELECT DISTINCT
                    tc.TeacherCourseId,
                    tc.TeacherId,
                    tc.BatchCourseId,
                    t.TeacherName,
                    t.EmployeeNumber,
                    b.BatchName,
                    c.CourseName,
                    c.CourseCode,
                    bc.SemesterNumber
                FROM Students s
                INNER JOIN Enrollments e
                    ON e.StudentId = s.StudentId
                INNER JOIN BatchCourses bc
                    ON bc.CourseId = e.CourseId
                    AND bc.BatchId = s.BatchId
                INNER JOIN TeacherCourses tc
                    ON tc.BatchCourseId = bc.BatchCourseId
                INNER JOIN Teachers t
                    ON tc.TeacherId = t.TeacherId
                INNER JOIN Batches b
                    ON bc.BatchId = b.BatchId
                INNER JOIN Courses c
                    ON bc.CourseId = c.CourseId
                WHERE s.StudentId = @StudentId
                    AND s.IsActive = 1
                    AND t.IsActive = 1
                ORDER BY c.CourseName";

            using SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@StudentId", studentId);

            await connection.OpenAsync();

            using SqlDataReader reader =
                await command.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                courses.Add(new TeacherCourse
                {
                    TeacherCourseId = reader.GetInt32(0),
                    TeacherId = reader.GetInt32(1),
                    BatchCourseId = reader.GetInt32(2),
                    TeacherName = reader.GetString(3),
                    EmployeeNumber = reader.GetString(4),
                    BatchName = reader.GetString(5),
                    CourseName = reader.GetString(6),
                    CourseCode = reader.GetString(7),
                    SemesterNumber = reader.GetInt32(8)
                });
            }

            return courses;
        }



        // Get answers with user names for a particular question
        public async Task<List<AcademicAnswer>> GetAnswersWithUserNamesAsync(
            int academicQuestionId)
        {
            List<AcademicAnswer> answers = new();

            using SqlConnection connection = _database.GetConnection();

            string query = @"
        SELECT
            a.AcademicAnswerId,
            a.AcademicQuestionId,
            a.UserId,
            a.UserRole,
            a.AnswerText,
            a.AnsweredAt,
            a.IsActive,
            CASE
                WHEN a.UserRole = 'Student'
                    THEN s.StudentName
                WHEN a.UserRole = 'Teacher'
                    THEN t.TeacherName
            END AS UserName
        FROM AcademicAnswers a
        LEFT JOIN Students s
            ON a.UserRole = 'Student'
            AND a.UserId = s.StudentId
        LEFT JOIN Teachers t
            ON a.UserRole = 'Teacher'
            AND a.UserId = t.TeacherId
        WHERE a.AcademicQuestionId = @AcademicQuestionId
          AND a.IsActive = 1
        ORDER BY a.AnsweredAt ASC";

            using SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue(
                "@AcademicQuestionId", academicQuestionId);

            await connection.OpenAsync();

            using SqlDataReader reader = await command.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                answers.Add(new AcademicAnswer
                {
                    AcademicAnswerId = reader.GetInt32(0),
                    AcademicQuestionId = reader.GetInt32(1),
                    UserId = reader.GetInt32(2),
                    UserRole = reader.GetString(3),
                    AnswerText = reader.GetString(4),
                    AnsweredAt = reader.GetDateTime(5),
                    IsActive = reader.GetBoolean(6),
                    UserName = reader.IsDBNull(7)
                        ? "Unknown User"
                        : reader.GetString(7)
                });
            }

            return answers;
        }

    }
}

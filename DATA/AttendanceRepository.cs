
using LAN_Department_Hub.MODELS;
using Microsoft.Data.SqlClient;

namespace LAN_Department_Hub.DATA
{
    public class AttendanceRepository
    {
        private readonly DatabaseConnection _database;

        public AttendanceRepository(DatabaseConnection database)
        {
            _database = database;
        }

        // 1. Get all attendance sessions
        public async Task<List<AttendanceSession>> GetAllSessionsAsync()
        {
            var sessions = new List<AttendanceSession>();

            using (SqlConnection connection = _database.GetConnection())
            {
                await connection.OpenAsync();

                string query = @"
                    SELECT AttendanceSessionId,
                           TeacherCourseId,
                           SessionDate,
                           StartedAt,
                           CreatedAt
                    FROM AttendanceSessions
                    ORDER BY AttendanceSessionId DESC";

                using (SqlCommand command = new SqlCommand(query, connection))
                using (SqlDataReader reader = await command.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        sessions.Add(new AttendanceSession
                        {
                            AttendanceSessionId = reader.GetInt32(0),
                            TeacherCourseId = reader.GetInt32(1),
                            SessionDate = reader.GetDateTime(2),
                            StartedAt = reader.GetDateTime(3),
                            CreatedAt = reader.GetDateTime(4)
                        });
                    }
                }
            }

            return sessions;
        }


        // 1A. Get attendance history for one teacher
        public async Task<List<AttendanceSession>> GetSessionsByTeacherIdAsync(
            int teacherId)
        {
            var sessions = new List<AttendanceSession>();

            using (SqlConnection connection = _database.GetConnection())
            {
                await connection.OpenAsync();

                string query = @"
            SELECT
                a.AttendanceSessionId,
                a.TeacherCourseId,
                a.SessionDate,
                a.StartedAt,
                a.CreatedAt,
                c.CourseName,
                c.CourseCode,
                b.BatchName
            FROM AttendanceSessions a
            INNER JOIN TeacherCourses tc
                ON a.TeacherCourseId = tc.TeacherCourseId
            INNER JOIN BatchCourses bc
                ON tc.BatchCourseId = bc.BatchCourseId
            INNER JOIN Courses c
                ON bc.CourseId = c.CourseId
            INNER JOIN Batches b
                ON bc.BatchId = b.BatchId
            WHERE tc.TeacherId = @TeacherId
            ORDER BY a.AttendanceSessionId DESC";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@TeacherId", teacherId);

                    using (SqlDataReader reader = await command.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            sessions.Add(new AttendanceSession
                            {
                                AttendanceSessionId = reader.GetInt32(0),
                                TeacherCourseId = reader.GetInt32(1),
                                SessionDate = reader.GetDateTime(2),
                                StartedAt = reader.GetDateTime(3),
                                CreatedAt = reader.GetDateTime(4),
                                CourseName = reader.GetString(5),
                                CourseCode = reader.GetString(6),
                                BatchName = reader.GetString(7)
                            });
                        }
                    }
                }
            }

            return sessions;
        }


        // 2. Start a new attendance session
        public async Task<int> StartSessionAsync(
            int teacherCourseId, int teacherId)
        {
            using (SqlConnection connection = _database.GetConnection())
            {
                await connection.OpenAsync();

                string query = @"
                    INSERT INTO AttendanceSessions (TeacherCourseId)
                    OUTPUT INSERTED.AttendanceSessionId
                    SELECT TeacherCourseId
                    FROM TeacherCourses
                    WHERE TeacherCourseId = @TeacherCourseId
                      AND TeacherId = @TeacherId";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue(
                        "@TeacherCourseId", teacherCourseId);

                    command.Parameters.AddWithValue(
                        "@TeacherId", teacherId);

                    object? result = await command.ExecuteScalarAsync();

                    if (result == null)
                    {
                        throw new Exception(
                            "Invalid teacher course assignment.");
                    }

                    return Convert.ToInt32(result);
                }
            }
        }

        // 3. Get students and their existing attendance status
        public async Task<List<AttendanceRecord>>
            GetStudentsForAttendanceAsync(
                int attendanceSessionId, int teacherId)
        {
            var records = new List<AttendanceRecord>();

            using (SqlConnection connection = _database.GetConnection())
            {
                await connection.OpenAsync();

                string query = @"
                    SELECT
                        s.StudentId,
                        s.StudentName,
                        s.RollNumber,
                        ISNULL(ar.Status, 'Absent') AS Status
                    FROM AttendanceSessions a
                    INNER JOIN TeacherCourses tc
                        ON tc.TeacherCourseId = a.TeacherCourseId
                    INNER JOIN BatchCourses bc
                        ON bc.BatchCourseId = tc.BatchCourseId
                    INNER JOIN Students s
                        ON s.BatchId = bc.BatchId
                    LEFT JOIN AttendanceRecords ar
                        ON ar.AttendanceSessionId = a.AttendanceSessionId
                       AND ar.StudentId = s.StudentId
                    WHERE a.AttendanceSessionId = @AttendanceSessionId
                      AND tc.TeacherId = @TeacherId
                      AND s.IsActive = 1
                    ORDER BY s.SectionId, s.RollNumber";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue(
                        "@AttendanceSessionId", attendanceSessionId);

                    command.Parameters.AddWithValue(
                        "@TeacherId", teacherId);

                    using (SqlDataReader reader =
                           await command.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            records.Add(new AttendanceRecord
                            {
                                AttendanceSessionId = attendanceSessionId,
                                StudentId = reader.GetInt32(0),
                                StudentName = reader.GetString(1),
                                RollNumber = reader.GetString(2),
                                Status = reader.GetString(3)
                            });
                        }
                    }
                }
            }

            return records;
        }

        // 4. Save or update attendance for a student
        public async Task SaveAttendanceAsync(
            int attendanceSessionId,
            int studentId,
            string status,
            int teacherId)
        {
            if (status != "Present" && status != "Absent")
            {
                throw new ArgumentException(
                    "Invalid attendance status.");
            }

            using (SqlConnection connection = _database.GetConnection())
            {
                await connection.OpenAsync();

                string query = @"
                    IF EXISTS
                    (
                        SELECT 1
                        FROM AttendanceRecords ar
                        INNER JOIN AttendanceSessions a
                            ON ar.AttendanceSessionId =
                               a.AttendanceSessionId
                        INNER JOIN TeacherCourses tc
                            ON a.TeacherCourseId =
                               tc.TeacherCourseId
                        INNER JOIN BatchCourses bc
                            ON tc.BatchCourseId =
                               bc.BatchCourseId
                        INNER JOIN Students s
                            ON ar.StudentId = s.StudentId
                        WHERE ar.AttendanceSessionId =
                              @AttendanceSessionId
                          AND ar.StudentId = @StudentId
                          AND tc.TeacherId = @TeacherId
                          AND s.BatchId = bc.BatchId
                    )
                    BEGIN
                        UPDATE AttendanceRecords
                        SET Status = @Status,
                            MarkedAt = CASE
                                WHEN @Status = 'Present'
                                THEN GETDATE()
                                ELSE NULL
                            END,
                            MarkedByTeacherId = @TeacherId
                        WHERE AttendanceSessionId =
                              @AttendanceSessionId
                          AND StudentId = @StudentId;
                    END
                    ELSE IF EXISTS
                    (
                        SELECT 1
                        FROM AttendanceSessions a
                        INNER JOIN TeacherCourses tc
                            ON a.TeacherCourseId =
                               tc.TeacherCourseId
                        INNER JOIN BatchCourses bc
                            ON tc.BatchCourseId =
                               bc.BatchCourseId
                        INNER JOIN Students s
                            ON s.BatchId = bc.BatchId
                        WHERE a.AttendanceSessionId =
                              @AttendanceSessionId
                          AND s.StudentId = @StudentId
                          AND tc.TeacherId = @TeacherId
                    )
                    BEGIN
                        INSERT INTO AttendanceRecords
                        (
                            AttendanceSessionId,
                            StudentId,
                            Status,
                            MarkedAt,
                            MarkedByTeacherId
                        )
                        VALUES
                        (
                            @AttendanceSessionId,
                            @StudentId,
                            @Status,
                            CASE
                                WHEN @Status = 'Present'
                                THEN GETDATE()
                                ELSE NULL
                            END,
                            @TeacherId
                        );
                    END
                    ELSE
                    BEGIN
                        THROW 50001,
                            'Student or teacher is not assigned to this session.',
                            1;
                    END";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue(
                        "@AttendanceSessionId", attendanceSessionId);

                    command.Parameters.AddWithValue(
                        "@StudentId", studentId);

                    command.Parameters.AddWithValue(
                        "@Status", status);

                    command.Parameters.AddWithValue(
                        "@TeacherId", teacherId);

                    await command.ExecuteNonQueryAsync();
                }
            }
        }




        // 5. Get attendance records for one student
        public async Task<List<StudentAttendanceRecordView>>
            GetStudentAttendanceRecordsAsync(int studentId)
        {
            var records = new List<StudentAttendanceRecordView>();

            using (SqlConnection connection = _database.GetConnection())
            {
                await connection.OpenAsync();

                string query = @"
                    SELECT
                        a.AttendanceSessionId,
                        c.CourseCode,
                        c.CourseName,
                        a.SessionDate,
                        ar.Status
                    FROM AttendanceRecords ar
                    INNER JOIN AttendanceSessions a
                        ON ar.AttendanceSessionId = a.AttendanceSessionId
                    INNER JOIN TeacherCourses tc
                        ON a.TeacherCourseId = tc.TeacherCourseId
                    INNER JOIN BatchCourses bc
                        ON tc.BatchCourseId = bc.BatchCourseId
                    INNER JOIN Courses c
                        ON bc.CourseId = c.CourseId
                    WHERE ar.StudentId = @StudentId
                    ORDER BY a.SessionDate DESC";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@StudentId", studentId);

                    using (SqlDataReader reader =
                           await command.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            records.Add(new StudentAttendanceRecordView
                            {
                                AttendanceSessionId = reader.GetInt32(0),
                                CourseCode = reader.GetString(1),
                                CourseName = reader.GetString(2),
                                SessionDate = reader.GetDateTime(3),
                                Status = reader.GetString(4)
                            });
                        }
                    }
                }
            }

            return records;
        }


        // 6. Get course-wise attendance summary for one student
        public async Task<List<StudentAttendanceView>>
            GetStudentAttendanceSummaryAsync(int studentId)
        {
            var summary = new List<StudentAttendanceView>();

            using (SqlConnection connection = _database.GetConnection())
            {
                await connection.OpenAsync();

                string query = @"
                    SELECT
                        c.CourseCode,
                        c.CourseName,
                        COUNT(ar.AttendanceRecordId) AS TotalSessions,
                        SUM(CASE
                            WHEN ar.Status = 'Present' THEN 1
                            ELSE 0
                        END) AS PresentCount,
                        SUM(CASE
                            WHEN ar.Status = 'Absent' THEN 1
                            ELSE 0
                        END) AS AbsentCount,
                        CAST(
                            SUM(CASE
                                WHEN ar.Status = 'Present' THEN 1.0
                                ELSE 0.0
                            END) * 100.0 /
                            NULLIF(COUNT(ar.AttendanceRecordId), 0)
                            AS DECIMAL(5,2)
                        ) AS AttendancePercentage
                    FROM AttendanceRecords ar
                    INNER JOIN AttendanceSessions a
                        ON ar.AttendanceSessionId = a.AttendanceSessionId
                    INNER JOIN TeacherCourses tc
                        ON a.TeacherCourseId = tc.TeacherCourseId
                    INNER JOIN BatchCourses bc
                        ON tc.BatchCourseId = bc.BatchCourseId
                    INNER JOIN Courses c
                        ON bc.CourseId = c.CourseId
                    WHERE ar.StudentId = @StudentId
                    GROUP BY c.CourseCode, c.CourseName
                    ORDER BY c.CourseCode";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@StudentId", studentId);

                    using (SqlDataReader reader =
                           await command.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            summary.Add(new StudentAttendanceView
                            {
                                CourseCode = reader.GetString(0),
                                CourseName = reader.GetString(1),
                                TotalSessions = reader.GetInt32(2),
                                PresentCount = reader.GetInt32(3),
                                AbsentCount = reader.GetInt32(4),
                                AttendancePercentage = reader.GetDecimal(5)
                            });
                        }
                    }
                }
            }

            return summary;
        }

        // 7. Get complete attendance reports for Admin
        public async Task<List<AdminAttendanceReport>>
            GetAdminAttendanceReportsAsync()
        {
            var reports = new List<AdminAttendanceReport>();

            using (SqlConnection connection = _database.GetConnection())
            {
                await connection.OpenAsync();

                string query = @"
            SELECT
                a.AttendanceSessionId,
                a.SessionDate,
                c.CourseName,
                c.CourseCode,
                b.BatchName,

                COUNT(DISTINCT s.StudentId) AS TotalStudents,

                COUNT(DISTINCT CASE
                    WHEN ar.Status = 'Present'
                    THEN s.StudentId
                END) AS PresentCount,

                COUNT(DISTINCT CASE
                    WHEN ar.Status = 'Absent'
                         OR ar.AttendanceRecordId IS NULL
                    THEN s.StudentId
                END) AS AbsentCount,

                CAST(
                    COUNT(DISTINCT CASE
                        WHEN ar.Status = 'Present'
                        THEN s.StudentId
                    END) * 100.0 /
                    NULLIF(COUNT(DISTINCT s.StudentId), 0)
                    AS DECIMAL(5,2)
                ) AS AttendancePercentage

            FROM AttendanceSessions a

            INNER JOIN TeacherCourses tc
                ON a.TeacherCourseId = tc.TeacherCourseId

            INNER JOIN BatchCourses bc
                ON tc.BatchCourseId = bc.BatchCourseId

            INNER JOIN Courses c
                ON bc.CourseId = c.CourseId

            INNER JOIN Batches b
                ON bc.BatchId = b.BatchId

            LEFT JOIN Students s
                ON s.BatchId = bc.BatchId
                AND s.IsActive = 1

            LEFT JOIN AttendanceRecords ar
                ON ar.AttendanceSessionId = a.AttendanceSessionId
                AND ar.StudentId = s.StudentId

            GROUP BY
                a.AttendanceSessionId,
                a.SessionDate,
                c.CourseName,
                c.CourseCode,
                b.BatchName

            ORDER BY a.SessionDate DESC;
        ";

                using (SqlCommand command = new SqlCommand(query, connection))
                using (SqlDataReader reader = await command.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        reports.Add(new AdminAttendanceReport
                        {
                            AttendanceSessionId = reader.GetInt32(0),
                            SessionDate = reader.GetDateTime(1),
                            CourseName = reader.GetString(2),
                            CourseCode = reader.GetString(3),
                            BatchName = reader.GetString(4),
                            TotalStudents = reader.GetInt32(5),
                            PresentCount = reader.GetInt32(6),
                            AbsentCount = reader.GetInt32(7),
                            AttendancePercentage = reader.IsDBNull(8)
                                ? 0
                                : reader.GetDecimal(8)
                        });
                    }
                }
            }

            return reports;
        }

    }
}

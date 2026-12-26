
using LAN_Department_Hub.DATA;
using LAN_Department_Hub.Services;
using LAN_Department_Hub.SERVICES;
using Microsoft.AspNetCore.Authentication.Cookies;

var builder = WebApplication.CreateBuilder(args);

// ==========================================
// 1. RAZOR PAGES
// ==========================================
builder.Services.AddRazorPages();

// Stack DSA - Session storage for question history
builder.Services.AddDistributedMemoryCache();

builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

// ==========================================
// 2. AUTHENTICATION
// ==========================================
builder.Services.AddAuthentication(
    CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Login";
        options.AccessDeniedPath = "/AccessDenied";
        options.ExpireTimeSpan = TimeSpan.FromHours(2);
        options.SlidingExpiration = true;
    });

// ==========================================
// 3. DATABASE CONNECTION
// ==========================================
builder.Services.AddScoped<DatabaseConnection>();

// ==========================================
// 4. USER MANAGEMENT
// ==========================================
builder.Services.AddScoped<UserService>();

// ==========================================
// 5. DEPARTMENT HIERARCHY
// ==========================================
builder.Services.AddScoped<DepartmentRepository>();
builder.Services.AddScoped<ProgramRepository>();
builder.Services.AddScoped<BatchRepository>();
builder.Services.AddScoped<SectionRepository>();

// ==========================================
// 6. STUDENT, COURSE AND ENROLLMENT
// ==========================================
builder.Services.AddScoped<StudentRepository>();
builder.Services.AddScoped<CourseRepository>();
builder.Services.AddScoped<EnrollmentRepository>();

builder.Services.AddScoped<StudentService>();
builder.Services.AddScoped<CourseService>();
builder.Services.AddScoped<EnrollmentService>();

// ==========================================
// 7. TEACHER MANAGEMENT
// ==========================================
builder.Services.AddScoped<TeacherRepository>();
builder.Services.AddScoped<TeacherService>();

builder.Services.AddScoped<TeacherCourseRepository>();
builder.Services.AddScoped<CourseConnectionRepository>();
builder.Services.AddScoped<TeacherCourseService>();

// ==========================================
// 8. BATCH COURSE MANAGEMENT
// ==========================================
builder.Services.AddScoped<BatchCourseRepository>();
builder.Services.AddScoped<BatchCourseService>();

// ==========================================
// 9. ASSIGNMENTS, LAB TASKS AND GRADING
// ==========================================
builder.Services.AddScoped<AssignmentRepository>();
builder.Services.AddScoped<LabTaskRepository>();
builder.Services.AddScoped<SubmissionRepository>();
builder.Services.AddScoped<GradeRepository>();
builder.Services.AddScoped<AttendanceRepository>();
builder.Services.AddScoped<QuizRepository>();
builder.Services.AddScoped<StudentQuizRepository>();
builder.Services.AddScoped<ResourceRepository>();
// Module 6 - Questions Repositories
builder.Services.AddScoped<AcademicQuestionRepository>();
builder.Services.AddScoped<AcademicAnswerRepository>();
builder.Services.AddScoped<TeacherQuestionBankRepository>();


// ==========================================
// 10. BUILD APPLICATION
// ==========================================
var app = builder.Build();

// ==========================================
// 11. HTTP REQUEST PIPELINE
// ==========================================
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseRouting();

app.UseSession();

app.UseAuthentication();

app.UseAuthorization();

app.MapStaticAssets();

app.MapRazorPages()
   .WithStaticAssets();

app.Run();

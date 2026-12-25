
using LAN_Department_Hub.DATA;
using LAN_Department_Hub.MODELS;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace LAN_Department_Hub.Pages
{
    [Authorize(Roles = "Student")]
    public class StudentAcademicQAModel : PageModel
    {
        private readonly AcademicQuestionRepository _questionRepository;
        private readonly AcademicAnswerRepository _answerRepository;

        public StudentAcademicQAModel(
            AcademicQuestionRepository questionRepository,
            AcademicAnswerRepository answerRepository)
        {
            _questionRepository = questionRepository;
            _answerRepository = answerRepository;
        }

        public List<AcademicQuestion> Questions { get; set; } = new();

        public List<TeacherCourse> AvailableCourses { get; set; } = new();

        public Dictionary<int, List<AcademicAnswer>> AnswersByQuestion
        { get; set; } = new();

        [BindProperty]
        public AcademicQuestion NewQuestion { get; set; } = new();

        [BindProperty]
        public AcademicAnswer NewAnswer { get; set; } = new();

        private int GetStudentId()
        {
            string? id = User.FindFirst("StudentId")?.Value;

            return int.TryParse(id, out int studentId)
                ? studentId
                : 0;
        }

        // Load courses, questions and their answers
        private async Task LoadDataAsync(int studentId)
        {
            AvailableCourses =
                await _questionRepository.GetStudentCoursesAsync(studentId);

            Questions =
                await _questionRepository.GetAllQuestionsAsync();

            AnswersByQuestion.Clear();

            foreach (var question in Questions)
            {
                AnswersByQuestion[question.AcademicQuestionId] =
                    await _answerRepository.GetAnswersWithUserNamesAsync(
                        question.AcademicQuestionId);
            }
        }

        // Display Academic Q&A page
        public async Task<IActionResult> OnGetAsync()
        {
            int studentId = GetStudentId();

            if (studentId <= 0)
                return Forbid();

            await LoadDataAsync(studentId);

            return Page();
        }

        // Post a new academic question
        public async Task<IActionResult> OnPostAskQuestionAsync()
        {
            int studentId = GetStudentId();

            if (studentId <= 0)
                return Forbid();

            await LoadDataAsync(studentId);

            if (string.IsNullOrWhiteSpace(NewQuestion.QuestionTitle))
            {
                ModelState.AddModelError(
                    "NewQuestion.QuestionTitle",
                    "Please enter a question title.");
            }

            if (string.IsNullOrWhiteSpace(NewQuestion.QuestionText))
            {
                ModelState.AddModelError(
                    "NewQuestion.QuestionText",
                    "Please enter your question.");
            }

            bool validCourse = AvailableCourses.Any(
                c => c.TeacherCourseId == NewQuestion.TeacherCourseId);

            if (!validCourse)
            {
                ModelState.AddModelError(
                    "NewQuestion.TeacherCourseId",
                    "Please select one of your enrolled courses.");
            }

            if (!ModelState.IsValid)
                return Page();

            NewQuestion.StudentId = studentId;

            bool success =
                await _questionRepository.AddQuestionAsync(NewQuestion);

            if (!success)
            {
                ModelState.AddModelError(
                    string.Empty,
                    "Question could not be posted.");

                return Page();
            }

            TempData["SuccessMessage"] =
                "Your academic question has been posted successfully!";

            return RedirectToPage();
        }

        // Submit an answer to an academic question
        public async Task<IActionResult> OnPostSubmitAnswerAsync()
        {
            int studentId = GetStudentId();

            if (studentId <= 0)
                return Forbid();

            if (NewAnswer.AcademicQuestionId <= 0 ||
                string.IsNullOrWhiteSpace(NewAnswer.AnswerText))
            {
                TempData["ErrorMessage"] =
                    "Please enter a valid answer.";

                return RedirectToPage();
            }

            if (NewAnswer.AnswerText.Length > 2000)
            {
                TempData["ErrorMessage"] =
                    "Answer cannot exceed 2000 characters.";

                return RedirectToPage();
            }

            // Verify that the question exists and is active
            List<AcademicQuestion> questions =
                await _questionRepository.GetAllQuestionsAsync();

            bool questionExists = questions.Any(
                q => q.AcademicQuestionId ==
                     NewAnswer.AcademicQuestionId);

            if (!questionExists)
                return NotFound();

            // Set logged-in student information
            NewAnswer.UserId = studentId;
            NewAnswer.UserRole = "Student";

            bool success =
                await _answerRepository.AddAnswerAsync(NewAnswer);

            if (!success)
            {
                TempData["ErrorMessage"] =
                    "Answer could not be submitted.";

                return RedirectToPage();
            }

            TempData["SuccessMessage"] =
                "Your answer has been submitted successfully!";

            return RedirectToPage();
        }
    }
}

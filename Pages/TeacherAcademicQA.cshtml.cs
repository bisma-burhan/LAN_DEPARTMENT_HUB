
using LAN_Department_Hub.DATA;
using LAN_Department_Hub.MODELS;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace LAN_Department_Hub.Pages
{
    [Authorize(Roles = "Teacher")]
    public class TeacherAcademicQAModel : PageModel
    {
        private readonly AcademicQuestionRepository _questionRepository;
        private readonly AcademicAnswerRepository _answerRepository;

        public TeacherAcademicQAModel(
            AcademicQuestionRepository questionRepository,
            AcademicAnswerRepository answerRepository)
        {
            _questionRepository = questionRepository;
            _answerRepository = answerRepository;
        }

        public List<AcademicQuestion> Questions { get; set; } = new();

        public Dictionary<int, List<AcademicAnswer>> AnswersByQuestion
        { get; set; } = new();

        [BindProperty]
        public AcademicAnswer NewAnswer { get; set; } = new();

        private int GetTeacherId()
        {
            string? id = User.FindFirst("TeacherId")?.Value;

            return int.TryParse(id, out int teacherId)
                ? teacherId
                : 0;
        }

        // Load teacher's questions and their answers
        private async Task LoadDataAsync(int teacherId)
        {
            Questions =
                await _questionRepository.GetQuestionsForTeacherAsync(
                    teacherId);

            AnswersByQuestion.Clear();

            foreach (var question in Questions)
            {
                AnswersByQuestion[question.AcademicQuestionId] =
                    await _answerRepository.GetAnswersWithUserNamesAsync(
                        question.AcademicQuestionId);
            }
        }

        // Display teacher academic Q&A
        public async Task<IActionResult> OnGetAsync()
        {
            int teacherId = GetTeacherId();

            if (teacherId <= 0)
                return Forbid();

            await LoadDataAsync(teacherId);

            return Page();
        }

        // Submit teacher's answer
        public async Task<IActionResult> OnPostSubmitAnswerAsync()
        {
            int teacherId = GetTeacherId();

            if (teacherId <= 0)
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

            // Verify question belongs to this teacher's assigned course
            Questions =
                await _questionRepository.GetQuestionsForTeacherAsync(
                    teacherId);

            bool questionExists = Questions.Any(
                q => q.AcademicQuestionId ==
                     NewAnswer.AcademicQuestionId);

            if (!questionExists)
                return NotFound();

            NewAnswer.UserId = teacherId;
            NewAnswer.UserRole = "Teacher";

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

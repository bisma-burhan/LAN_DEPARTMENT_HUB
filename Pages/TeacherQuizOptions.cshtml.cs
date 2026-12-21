
using LAN_Department_Hub.DATA;
using LAN_Department_Hub.MODELS;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace LAN_Department_Hub.Pages
{
    [Authorize(Roles = "Teacher")]
    public class TeacherQuizOptionsModel : PageModel
    {
        private readonly QuizRepository _quizRepository;

        public TeacherQuizOptionsModel(QuizRepository quizRepository)
        {
            _quizRepository = quizRepository;
        }

        public QuizQuestion? CurrentQuestion { get; set; }

        public List<QuizOption> Options { get; set; } = new();

        [BindProperty]
        public List<QuizOption> NewOptions { get; set; } = new()
        {
            new QuizOption(),
            new QuizOption(),
            new QuizOption(),
            new QuizOption()
        };

        [BindProperty]
        public int CorrectOptionIndex { get; set; } = -1;

        private int GetTeacherId()
        {
            string? teacherId = User.FindFirst("TeacherId")?.Value;

            if (string.IsNullOrEmpty(teacherId))
                throw new Exception("Teacher ID not found.");

            return int.Parse(teacherId);
        }

        public async Task<IActionResult> OnGetAsync(int questionId)
        {
            int teacherId = GetTeacherId();

            await LoadPageDataAsync(questionId, teacherId);

            if (CurrentQuestion == null)
                return NotFound();

            return Page();
        }

        public async Task<IActionResult> OnPostAddOptionsAsync(int questionId)
        {
            int teacherId = GetTeacherId();

            try
            {
                CurrentQuestion = await _quizRepository
                    .GetQuestionByIdAsync(questionId, teacherId);

                if (CurrentQuestion == null)
                    return NotFound();

                if (NewOptions == null || NewOptions.Count != 4)
                {
                    throw new Exception("Exactly four options are required.");
                }

                if (CorrectOptionIndex < 0 || CorrectOptionIndex > 3)
                {
                    throw new Exception("Please select one correct answer.");
                }

                for (int i = 0; i < NewOptions.Count; i++)
                {
                    NewOptions[i].QuestionId = questionId;
                    NewOptions[i].IsCorrect = (i == CorrectOptionIndex);
                }

                await _quizRepository.AddOptionsForExistingQuestionAsync(
                    questionId, NewOptions, teacherId);

                TempData["SuccessMessage"] =
                    "All four options added successfully!";

                return RedirectToPage(new { questionId });
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);

                await LoadPageDataAsync(questionId, teacherId);

                return Page();
            }
        }

        private async Task LoadPageDataAsync(int questionId, int teacherId)
        {
            CurrentQuestion = await _quizRepository
                .GetQuestionByIdAsync(questionId, teacherId);

            if (CurrentQuestion != null)
            {
                Options = await _quizRepository
                    .GetOptionsByQuestionIdAsync(questionId, teacherId);
            }
        }
    }
}

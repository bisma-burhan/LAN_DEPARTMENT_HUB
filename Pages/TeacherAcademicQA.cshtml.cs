
using LAN_Department_Hub.DATA;
using LAN_Department_Hub.MODELS;
using LAN_Department_Hub.DSA;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Linq;
using System.Text.Json;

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

        // Stack history: most recently viewed question first
        public List<AcademicQuestion> ViewedQuestions { get; set; } = new();

        [BindProperty]
        public AcademicAnswer NewAnswer { get; set; } = new();

        private int GetTeacherId()
        {
            string? id = User.FindFirst("TeacherId")?.Value;

            return int.TryParse(id, out int teacherId)
                ? teacherId
                : 0;
        }

        // Restore Stack from Session
        private StackDSA<int> GetHistoryStack()
        {
            string? json = HttpContext.Session.GetString(
                "TeacherQAStackHistory");

            List<int> ids = string.IsNullOrEmpty(json)
                ? new List<int>()
                : JsonSerializer.Deserialize<List<int>>(json)
                    ?? new List<int>();

            StackDSA<int> stack = new StackDSA<int>();

            // Restore original Stack order
            for (int i = ids.Count - 1; i >= 0; i--)
            {
                stack.Push(ids[i]);
            }

            return stack;
        }

        // Save Stack into Session
        private void SaveHistoryStack(StackDSA<int> stack)
        {
            List<int> ids = new();

            while (!stack.IsEmpty())
            {
                ids.Add(stack.Pop());
            }

            HttpContext.Session.SetString(
                "TeacherQAStackHistory",
                JsonSerializer.Serialize(ids));
        }

        // Load teacher's questions and answers using Queue (FIFO)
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

            // QUEUE: Process unanswered questions first
            QueueDSA<AcademicQuestion> pendingQueue =
                new QueueDSA<AcademicQuestion>();

            var pendingQuestions = Questions
                .Where(q =>
                    !AnswersByQuestion[q.AcademicQuestionId]
                        .Any(a => a.UserRole == "Teacher"))
                .OrderBy(q => q.PostedAt)
                .ToList();

            foreach (var question in pendingQuestions)
            {
                pendingQueue.Enqueue(question);
            }

            List<AcademicQuestion> fifoQuestions = new();

            while (!pendingQueue.IsEmpty())
            {
                AcademicQuestion? question = pendingQueue.Dequeue();

                if (question != null)
                {
                    fifoQuestions.Add(question);
                }
            }

            var answeredQuestions = Questions
                .Where(q =>
                    AnswersByQuestion[q.AcademicQuestionId]
                        .Any(a => a.UserRole == "Teacher"))
                .ToList();

            Questions = fifoQuestions
                .Concat(answeredQuestions)
                .ToList();

            // STACK: Load recently viewed question history
            ViewedQuestions.Clear();

            StackDSA<int> historyStack = GetHistoryStack();

            while (!historyStack.IsEmpty())
            {
                int questionId = historyStack.Pop();

                var question = Questions.FirstOrDefault(
                    q => q.AcademicQuestionId == questionId);

                if (question != null)
                {
                    ViewedQuestions.Add(question);
                }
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

        // Add selected question to Stack history
        public async Task<IActionResult> OnPostViewQuestionAsync(
            int questionId)
        {
            int teacherId = GetTeacherId();

            if (teacherId <= 0)
                return Forbid();

            var questions =
                await _questionRepository.GetQuestionsForTeacherAsync(
                    teacherId);

            bool questionExists = questions.Any(
                q => q.AcademicQuestionId == questionId);

            if (!questionExists)
                return NotFound();

            StackDSA<int> historyStack = GetHistoryStack();

            historyStack.Push(questionId);

            SaveHistoryStack(historyStack);

            return RedirectToPage();
        }

        // Remove latest question from Stack history
        public IActionResult OnPostBackHistory()
        {
            int teacherId = GetTeacherId();

            if (teacherId <= 0)
                return Forbid();

            StackDSA<int> historyStack = GetHistoryStack();

            if (!historyStack.IsEmpty())
            {
                historyStack.Pop();
            }

            SaveHistoryStack(historyStack);

            return RedirectToPage();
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

            // Verify question belongs to teacher's assigned course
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

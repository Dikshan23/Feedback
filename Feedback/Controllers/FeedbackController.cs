using Microsoft.AspNetCore.Mvc;
using FeedbackApp.Models;

namespace FeedbackApp.Controllers
{
    public class FeedbackController : Controller
    {
        // Load Feedback Form
        public IActionResult Index(string userId)
        {
            // Read cookie for theme
            string theme = Request.Cookies["Theme"] ?? "light";

            // Generate unique FeedbackId
            string feedbackId = Guid.NewGuid().ToString();

            var model = new FeedbackModel
            {
                UserId = userId,
                Theme = theme,
                FeedbackId = feedbackId
            };

            return View(model);
        }

        // Save user preference (Theme) in cookie
        [HttpPost]
        public IActionResult SetTheme(string theme, string userId)
        {
            Response.Cookies.Append("Theme", theme, new CookieOptions
            {
                Expires = DateTime.Now.AddMinutes(30)
            });

            return RedirectToAction("Index", new { userId = userId });
        }

        // Handle form submission
        [HttpPost]
        public IActionResult Submit(FeedbackModel model)
        {
            // Ensure theme is updated from cookies
            model.Theme = Request.Cookies["Theme"] ?? "light";

            // Extra safety: If UserId is missing, try query string
            if (string.IsNullOrEmpty(model.UserId))
            {
                model.UserId = Request.Query["userId"];
            }

            return View("Result", model);
        }
    }
}

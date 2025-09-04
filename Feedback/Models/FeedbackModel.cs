namespace FeedbackApp.Models
{
    public class FeedbackModel
    {
        public string? UserId { get; set; }     // From Query String
        public string? Theme { get; set; }      // From Cookies
        public string? FeedbackId { get; set; } // Hidden Field
        public string? Message { get; set; }    // User feedback text
    }
}

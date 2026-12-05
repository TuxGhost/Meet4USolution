namespace DIT.MVC.Models
{
    public class ErrorViewModel
    {
        public string? RequestId { get; set; }

        public bool ShowRequestId => !string.IsNullOrEmpty(RequestId);
        public Exception? Exception { get; set; } = null;
        public string? Path { get; set; } = null;
    }
}
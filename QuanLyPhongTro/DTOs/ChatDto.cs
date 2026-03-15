namespace QuanLyPhongTro.DTOs
{
    public class ChatRequest
    {
        public string Message { get; set; } = string.Empty;
        public string? UserId { get; set; }
        // Tên trang hiện tại người dùng đang ở (VD: "/", "/khachthue", "/chutro")
        public string? PageContext { get; set; }
    }

    public class ChatResponse
    {
        public string Reply { get; set; } = string.Empty;
        public bool Success { get; set; }
        public List<string>? SuggestedQuestions { get; set; }
    }
}

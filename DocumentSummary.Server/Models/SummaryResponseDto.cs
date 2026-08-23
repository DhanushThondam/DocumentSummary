namespace DocumentSummary.Server.Models
{
    public class SummaryResponseDto
    {
        public bool Success { get; set; }
        public string Summary { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
    }
}
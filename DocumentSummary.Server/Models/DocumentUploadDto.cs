namespace DocumentSummary.Server.Models
{
    public class DocumentUploadDto
    {
        public IFormFile? File { get; set; }
        public string Length { get; set; } = "medium";
        public string Model { get; set; } = "gemini-2.5-flash";
    }
}
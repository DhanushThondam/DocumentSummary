using DocumentSummary.Server.Models;
using Microsoft.AspNetCore.Mvc;
using System.Text;
using System.Text.Json;
using UglyToad.PdfPig;

namespace DocumentSummary.Server.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DocumentController : ControllerBase
    {
        private readonly HttpClient _httpClient;
        private readonly IConfiguration _configuration;

        public DocumentController(HttpClient httpClient, IConfiguration configuration)
        {
            _httpClient = httpClient;
            _configuration = configuration;
        }

        [HttpPost("summarize")]
        public async Task<IActionResult> Summarize([FromForm] DocumentUploadDto dto)
        {
            _httpClient.Timeout = TimeSpan.FromSeconds(30);

            var file = dto.File;
            var length = dto.Length;

            if (file == null || file.Length == 0)
            {
                return BadRequest(new SummaryResponseDto { Success = false, Message = "Please upload a valid file." });
            }

            string apiKey = _configuration["GeminiApiKey"] ?? string.Empty;
            if (string.IsNullOrEmpty(apiKey) || apiKey == "YOUR_ACTUAL_GEMINI_API_KEY_HERE")
            {
                return BadRequest(new SummaryResponseDto { Success = false, Message = "Gemini API key is missing or invalid in appsettings.json." });
            }

            try
            {
                // Dynamic discovery focused on Flash models
                string listModelsUrl = $"https://generativelanguage.googleapis.com/v1beta/models?key={apiKey}";
                var listResponse = await _httpClient.GetAsync(listModelsUrl);
                string listResponseString = await listResponse.Content.ReadAsStringAsync();

                string selectedModelName = "models/gemini-1.5-flash"; // Reliable default fallback

                if (listResponse.IsSuccessStatusCode)
                {
                    using var listDoc = JsonDocument.Parse(listResponseString);
                    var modelsArray = listDoc.RootElement.GetProperty("models");
                    var flashModels = new List<string>();

                    foreach (var m in modelsArray.EnumerateArray())
                    {
                        string name = m.GetProperty("name").GetString() ?? "";
                        var supportedMethods = m.GetProperty("supportedGenerationMethods").EnumerateArray();
                        bool supportsGenerate = supportedMethods.Any(method => method.GetString() == "generateContent");

                        if (supportsGenerate && name.Contains("flash", StringComparison.OrdinalIgnoreCase))
                        {
                            flashModels.Add(name);
                        }
                    }

                    // Prioritize Gemini 3 Flash or 2.5/1.5 Flash
                    selectedModelName = flashModels.FirstOrDefault(m => m.Contains("gemini-3-flash", StringComparison.OrdinalIgnoreCase))
                                       ?? flashModels.FirstOrDefault(m => m.Contains("gemini-2.5-flash", StringComparison.OrdinalIgnoreCase))
                                       ?? flashModels.FirstOrDefault()
                                       ?? "models/gemini-1.5-flash";
                }

                // Extract Document Content
                string extension = Path.GetExtension(file.FileName).ToLower();
                string prompt = $"You are an expert document summarizer. Generate a clear, structured summary with a {length} length. Include key points with bullet points:";
                Dictionary<string, object> requestPayload;

                if (extension == ".pdf")
                {
                    using var stream = file.OpenReadStream();
                    using var pdf = PdfDocument.Open(stream);
                    var sb = new StringBuilder();

                    foreach (var page in pdf.GetPages())
                    {
                        sb.AppendLine(page.Text);
                    }

                    string extractedText = sb.ToString();
                    if (string.IsNullOrWhiteSpace(extractedText))
                    {
                        return BadRequest(new SummaryResponseDto { Success = false, Message = "Could not extract text. The PDF may be scanned or image-only." });
                    }

                    requestPayload = new Dictionary<string, object>
                    {
                        ["contents"] = new[]
                        {
                            new { parts = new object[] { new { text = $"{prompt}\n\nDocument Content:\n{extractedText}" } } }
                        }
                    };
                }
                else if (extension == ".png" || extension == ".jpg" || extension == ".jpeg")
                {
                    using var ms = new MemoryStream();
                    await file.CopyToAsync(ms);
                    string base64Image = Convert.ToBase64String(ms.ToArray());
                    string mimeType = extension == ".png" ? "image/png" : "image/jpeg";

                    requestPayload = new Dictionary<string, object>
                    {
                        ["contents"] = new[]
                        {
                            new
                            {
                                parts = new object[]
                                {
                                    new { text = prompt },
                                    new { inline_data = new { mime_type = mimeType, data = base64Image } }
                                }
                            }
                        }
                    };
                }
                else
                {
                    return BadRequest(new SummaryResponseDto { Success = false, Message = "Unsupported file type. Upload PDF, PNG, or JPG." });
                }

                // Call Gemini API
                string generateUrl = $"https://generativelanguage.googleapis.com/v1beta/{selectedModelName}:generateContent?key={apiKey}";
                var jsonContent = new StringContent(JsonSerializer.Serialize(requestPayload), Encoding.UTF8, "application/json");

                var response = await _httpClient.PostAsync(generateUrl, jsonContent);
                string responseString = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    return StatusCode((int)response.StatusCode, new SummaryResponseDto { Success = false, Message = $"Gemini API Error ({response.StatusCode}): {responseString}" });
                }

                using var doc = JsonDocument.Parse(responseString);
                string summaryText = doc.RootElement
                    .GetProperty("candidates")[0]
                    .GetProperty("content")
                    .GetProperty("parts")[0]
                    .GetProperty("text")
                    .GetString() ?? "No summary generated.";

                return Ok(new SummaryResponseDto { Success = true, Summary = summaryText });
            }
            catch (TaskCanceledException)
            {
                return StatusCode(504, new SummaryResponseDto { Success = false, Message = "Request timed out while contacting Gemini API." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new SummaryResponseDto { Success = false, Message = $"Processing error: {ex.Message}" });
            }
        }
    }
}
# 📄 AI Document Summary Assistant
A full-stack web application that generates concise, structured summaries from uploaded PDFs or image files using Google's Gemini AI.

## 🚀 Features
* **Multimodal File Support:** Upload text-based PDFs or image files (`.png`, `.jpg`, `.jpeg`).
* **Customizable Lengths:** Toggle between Short, Medium, or Detailed summary depth.
* **Modern UI/UX:** Responsive 2-column split dashboard styled with dark mode aesthetics and drag-and-drop support.
* **AI Integration:** Direct integration with Google's Gemini API for fast OCR and text extraction.

## 🛠️ Tech Stack
* **Frontend:** Vue 3, Vite, Axios, Marked (Markdown rendering)
* **Backend:** ASP.NET Core 8 Web API, C#
* **PDF Processing:** PdfPig
* **AI Model:** Google Gemini API (`gemini-3-flash-preview`)

## 💻 Local Setup Instructions
### Prerequisites
* [.NET 8 SDK](https://dotnet.microsoft.com/download)
* [Node.js (v18+)](https://nodejs.org/)
* A Gemini API Key from [Google AI Studio](https://aistudio.google.com/)

### 1. Backend Setup
```bash
cd DocumentSummary.Server
# Edit appsettings.json and paste your GeminiApiKey
dotnet restore
dotnet run
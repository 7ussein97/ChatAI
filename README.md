# ChatAI - AI-Powered Advisor Chatbot

A modern ASP.NET Core 8.0 web application that provides an AI-powered chat interface using Google's Gemini 1.5 Pro model.

![.NET](https://img.shields.io/badge/.NET-8.0-512BD4?style=flat-square&logo=dotnet)
![Google Gemini](https://img.shields.io/badge/Google-Gemini%201.5%20Pro-4285F4?style=flat-square&logo=google)
![License](https://img.shields.io/badge/License-MIT-green?style=flat-square)

## 🚀 Features

- **AI-Powered Responses** - Leverages Google Gemini 1.5 Pro for intelligent, context-aware responses
- **Modern UI** - Clean, responsive chat interface with Bootstrap 5
- **Real-time Loading Indicators** - Visual feedback during AI processing
- **Configurable Advisor Roles** - Easily switch between different advisor personas (Automotive, Academic, Career, etc.)

## 📋 Prerequisites

- [.NET 8.0 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- Google AI API Key (Get one from [Google AI Studio](https://aistudio.google.com/))

## ⚙️ Configuration

1. Clone the repository:
   ```bash
   git clone https://github.com/7ussein97/ChatAI.git
   cd ChatAI
   ```

2. Add your Google AI API key to `AskAi/appsettings.json`:
   ```json
   {
     "GoogleAI": {
       "ApiKey": "YOUR_API_KEY_HERE"
     }
   }
   ```

   > ⚠️ **Important**: Never commit your API key to version control. Use user secrets or environment variables for production.

## 🏃 Running the Application

```bash
cd AskAi
dotnet run
```

The application will start at `https://localhost:5001` or `http://localhost:5000`.

## 🏗️ Project Structure

```
AskAi/
├── Controllers/
│   └── HomeController.cs      # Main controller handling chat requests
├── Models/
│   └── AdvisorModel.cs        # Advisor persona configurations
├── Service/
│   └── GeminiService.cs       # Google Gemini AI integration
├── Views/
│   ├── Home/
│   │   └── Index.cshtml       # Chat interface
│   └── Shared/
│       └── _Layout.cshtml     # Main layout template
└── wwwroot/                   # Static assets (CSS, JS)
```

## 🎭 Advisor Personas

The application supports multiple advisor personas. Currently configured:

- **Automotive Service Advisor** - AI-powered diagnostics and repair guidance

To switch personas, modify the prompt in `HomeController.cs`:
```csharp
var prompt = $"{advisor.AutomotiveServiceAdvisor}\n User Query: {userInput}";
```

## 🛠️ Technologies Used

- **ASP.NET Core 8.0** - Web framework
- **Mscc.GenerativeAI** - Google Gemini API client library
- **Bootstrap 5** - CSS framework
- **BoxIcons** - Icon library
- **jQuery** - JavaScript library

## 📄 License

This project is licensed under the MIT License.

## 🤝 Contributing

Contributions are welcome! Feel free to submit issues and pull requests.

---

Made with ❤️ using .NET and Google Gemini AI

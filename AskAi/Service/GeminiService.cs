using Mscc.GenerativeAI;


public class GeminiService
{
    private readonly GoogleAI _googleAI;
    private readonly GenerativeModel _model;

    public GeminiService(IConfiguration configuration)
    {
        var apiKey = configuration["GoogleAI:ApiKey"];
        _googleAI = new GoogleAI(apiKey: apiKey);
        _model = _googleAI.GenerativeModel(model: Model.Gemini15Pro);
    }

    public async Task<string> GenerateAdvisorResponse(string prompt)
    {
        var response = await _model.GenerateContent(prompt);
        return response.Text;
    }
}

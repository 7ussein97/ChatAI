using AskAi.Models;

using Microsoft.AspNetCore.Mvc;
namespace AskAi.Controllers;
public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;
    private readonly GeminiService _geminiService;


    public HomeController(ILogger<HomeController> logger, GeminiService geminiService)
    {
        _logger = logger;
        _geminiService = geminiService;
    }

    public IActionResult Index()
    {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Index(string userInput)
    {
        var advisor = new AdvisorModel();
       // var prompt = $"{advisor.SmartCollgeAdviser}\n{advisor.AcademicExpertise}\n{advisor.CollegeAdviser}\n{advisor.CareerCounselor}\n User Query: {userInput}";
        var prompt = $"{advisor.AutomotiveServiceAdvisor}\n User Query: {userInput}";

        var response = await _geminiService.GenerateAdvisorResponse(prompt);
        ViewBag.Response = response;
        return View();
    }
}

using Microsoft.AspNetCore.Mvc;
using Sentiment.Application.Interfaces;

namespace Sentiment.Web.Controllers;

public class InsightsController : Controller
{
    private readonly IInsightsService _insightsService;

    public InsightsController(IInsightsService insightsService)
    {
        _insightsService = insightsService;
    }

    public IActionResult Index()
    {
        var model = _insightsService.GetInsights();
        return View(model);
    }
}

using Microsoft.AspNetCore.Mvc;
using Sentiment.Application.DTOs;
using Sentiment.Application.Interfaces;

namespace Sentiment.Web.Controllers;

public class BatchController : Controller
{
    private readonly ISentimentAnalysisService _analysisService;

    public BatchController(ISentimentAnalysisService analysisService)
    {
        _analysisService = analysisService;
    }

    public IActionResult Index()
    {
        return View(new BatchAnalysisViewModel());
    }

    [HttpPost]
    public IActionResult Analyze(BatchAnalysisViewModel model)
    {
        if (string.IsNullOrWhiteSpace(model.BatchText))
            return RedirectToAction("Index");

        var lines = model.BatchText.Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        var results = _analysisService.AnalyzeBatch(lines);

        model.Results = results;
        model.TotalProcessed = results.Count;
        model.PositiveCount = results.Count(r => r.Sentiment == "Positive");
        model.NegativeCount = results.Count(r => r.Sentiment == "Negative");

        return View("Index", model);
    }
}

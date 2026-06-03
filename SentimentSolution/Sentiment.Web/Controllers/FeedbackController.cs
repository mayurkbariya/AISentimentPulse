using Microsoft.AspNetCore.Mvc;
using Sentiment.Application.DTOs;
using Sentiment.Application.Interfaces;

namespace Sentiment.Web.Controllers;

public class FeedbackController : Controller
{
    private readonly ISentimentAnalysisService _analysisService;

    public FeedbackController(ISentimentAnalysisService analysisService)
    {
        _analysisService = analysisService;
    }

    public IActionResult Index()
    {
        return View(new FeedbackViewModel());
    }

    [HttpPost]
    public IActionResult Analyze(FeedbackViewModel model)
    {
        if (string.IsNullOrWhiteSpace(model.FeedbackText))
            return RedirectToAction("Index");

        model.Result = _analysisService.Analyze(model.FeedbackText);
        return View("Index", model);
    }

    [HttpPost]
    public IActionResult AnalyzeAjax([FromBody] FeedbackRequest request)
    {
        if (string.IsNullOrWhiteSpace(request?.Text))
            return Json(new AnalysisResult { Sentiment = "Error", Confidence = 0 });

        var result = _analysisService.Analyze(request.Text);
        return Json(result);
    }
}

using Microsoft.AspNetCore.Mvc;
using Sentiment.Application.DTOs;
using Sentiment.Application.Interfaces;

namespace Sentiment.Web.Controllers;

public class AnalyticsController : Controller
{
    private readonly IDashboardService _dashboardService;

    public AnalyticsController(IDashboardService dashboardService)
    {
        _dashboardService = dashboardService;
    }

    public IActionResult Index()
    {
        var dashboard = _dashboardService.GetDashboardData();
        return View(dashboard.Charts);
    }
}

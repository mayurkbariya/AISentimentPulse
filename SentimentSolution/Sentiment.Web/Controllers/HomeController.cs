using Microsoft.AspNetCore.Mvc;
using Sentiment.Application.Interfaces;

namespace Sentiment.Web.Controllers;

public class HomeController : Controller
{
    private readonly IDashboardService _dashboardService;

    public HomeController(IDashboardService dashboardService)
    {
        _dashboardService = dashboardService;
    }

    public IActionResult Index()
    {
        var model = _dashboardService.GetDashboardData();
        return View(model);
    }
}

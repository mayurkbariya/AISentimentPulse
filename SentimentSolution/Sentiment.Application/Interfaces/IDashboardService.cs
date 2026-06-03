using Sentiment.Application.DTOs;

namespace Sentiment.Application.Interfaces;

public interface IDashboardService
{
    DashboardViewModel GetDashboardData();
}

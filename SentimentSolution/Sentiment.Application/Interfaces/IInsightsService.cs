using Sentiment.Application.DTOs;

namespace Sentiment.Application.Interfaces;

public interface IInsightsService
{
    InsightsViewModel GetInsights();
}

using Microsoft.Extensions.DependencyInjection;
using Sentiment.Application.Interfaces;
using Sentiment.Application.Services;
using Sentiment.Domain.Interfaces;
using Sentiment.Infrastructure.ML;

namespace Sentiment.Infrastructure.DI;

/// <summary>
/// Extension methods for registering Clean Architecture services with DI.
/// </summary>
public static class DependencyInjection
{
    public static IServiceCollection AddSentimentApplication(this IServiceCollection services)
    {
        // Domain services (implemented in Infrastructure)
        services.AddSingleton<ISentimentPredictionService, SentimentPredictionService>();

        // Application services
        services.AddSingleton<ISentimentAnalysisService, SentimentAnalysisService>();
        services.AddSingleton<IDashboardService, DashboardService>();
        services.AddSingleton<IInsightsService, InsightsService>();

        return services;
    }
}

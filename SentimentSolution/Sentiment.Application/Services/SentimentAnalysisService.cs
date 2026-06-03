using Sentiment.Application.DTOs;
using Sentiment.Application.Interfaces;
using Sentiment.Domain.Interfaces;

namespace Sentiment.Application.Services;

public class SentimentAnalysisService : ISentimentAnalysisService
{
    private readonly ISentimentPredictionService _predictionService;

    public SentimentAnalysisService(ISentimentPredictionService predictionService)
    {
        _predictionService = predictionService;
    }

    public AnalysisResult Analyze(string text)
    {
        if (!_predictionService.IsLoaded)
        {
            return new AnalysisResult
            {
                Sentiment = "Unknown",
                Confidence = 0,
                RiskLevel = "Unavailable",
                Recommendation = "Model not loaded. Train the model first.",
                SentimentIcon = "question",
                SentimentColor = "secondary"
            };
        }

        var prediction = _predictionService.Predict(text);
        var isPositive = prediction.PredictedLabel;
        var confidence = isPositive ? prediction.Probability : (1f - prediction.Probability);

        var sentiment = isPositive ? "Positive" : "Negative";
        var icon = isPositive ? "emoji_happy" : "emoji_sad";
        var color = isPositive ? "success" : "danger";

        var riskLevel = isPositive
            ? confidence switch
            {
                >= 0.95f => "Very Low",
                >= 0.80f => "Low",
                >= 0.60f => "Moderate",
                _ => "Low"
            }
            : confidence switch
            {
                >= 0.95f => "Critical",
                >= 0.80f => "High",
                >= 0.60f => "Moderate",
                _ => "Low"
            };

        var recommendation = isPositive
            ? "Customer is satisfied. Consider leveraging this positive feedback in marketing materials."
            : "Customer is dissatisfied. Prioritize follow-up and address the concerns raised.";

        return new AnalysisResult
        {
            Sentiment = sentiment,
            Confidence = Math.Round(confidence * 100, 1),
            RiskLevel = riskLevel,
            Recommendation = recommendation,
            SentimentIcon = icon,
            SentimentColor = color
        };
    }

    public List<BatchResult> AnalyzeBatch(string[] lines)
    {
        var results = new List<BatchResult>();
        for (int i = 0; i < lines.Length; i++)
        {
            if (string.IsNullOrWhiteSpace(lines[i])) continue;
            var result = Analyze(lines[i]);
            results.Add(new BatchResult
            {
                Index = i + 1,
                Text = lines[i].Length > 60 ? lines[i][..60] + "..." : lines[i],
                Sentiment = result.Sentiment,
                Confidence = result.Confidence,
                SentimentColor = result.SentimentColor
            });
        }
        return results;
    }
}

using Sentiment.Application.DTOs;

namespace Sentiment.Application.Interfaces;

/// <summary>
/// Application service for sentiment analysis operations.
/// Orchestrates domain predictions into application DTOs.
/// </summary>
public interface ISentimentAnalysisService
{
    AnalysisResult Analyze(string text);
    List<BatchResult> AnalyzeBatch(string[] lines);
}

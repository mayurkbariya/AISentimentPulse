namespace Sentiment.Domain.Entities;

/// <summary>
/// Internal model for ML.NET pipeline (bool label).
/// </summary>
public class SentimentData
{
    public string SentimentText { get; set; } = "";
    public bool Sentiment { get; set; }
}

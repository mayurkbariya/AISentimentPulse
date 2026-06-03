namespace Sentiment.Domain.Entities;

/// <summary>
/// Model for loading the dataset CSV (Text,Label with Positive/Negative string labels).
/// </summary>
public class SentimentDataRaw
{
    public string Text { get; set; } = "";
    public string Label { get; set; } = "";
}

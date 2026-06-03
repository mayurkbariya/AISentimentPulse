namespace Sentiment.Application.DTOs;

public class AnalysisResult
{
    public string Sentiment { get; set; } = "";
    public double Confidence { get; set; }
    public string RiskLevel { get; set; } = "";
    public string Recommendation { get; set; } = "";
    public string SentimentIcon { get; set; } = "";
    public string SentimentColor { get; set; } = "";
}

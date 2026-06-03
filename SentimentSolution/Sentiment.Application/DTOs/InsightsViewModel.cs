namespace Sentiment.Application.DTOs;

public class InsightsViewModel
{
    public List<string> Strengths { get; set; } = new();
    public List<StrengthDetail> StrengthDetails { get; set; } = new();
    public List<string> Weaknesses { get; set; } = new();
    public List<WeaknessDetail> WeaknessDetails { get; set; } = new();
    public double OverallSentimentScore { get; set; }
    public int TotalReviews { get; set; }
    public int PositiveCount { get; set; }
    public int NegativeCount { get; set; }
}

public class StrengthDetail
{
    public string Title { get; set; } = "";
    public string Description { get; set; } = "";
    public double Percentage { get; set; }
    public string Icon { get; set; } = "";
}

public class WeaknessDetail
{
    public string Title { get; set; } = "";
    public string Description { get; set; } = "";
    public double Percentage { get; set; }
    public string Icon { get; set; } = "";
}

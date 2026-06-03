namespace Sentiment.Application.DTOs;

public class DashboardViewModel
{
    public int TotalReviews { get; set; }
    public int PositiveReviews { get; set; }
    public int NegativeReviews { get; set; }
    public double SentimentScore { get; set; }
    public double CustomerSatisfactionIndex { get; set; }
    public List<ReviewSummary> RecentReviews { get; set; } = new();
    public ChartData Charts { get; set; } = new();
}

public class ReviewSummary
{
    public string Text { get; set; } = "";
    public string Sentiment { get; set; } = "";
    public double Confidence { get; set; }
    public DateTime Date { get; set; }
}

public class ChartData
{
    public int Positive { get; set; }
    public int Negative { get; set; }
    public int Neutral { get; set; }
    public List<TrendPoint> DailyTrend { get; set; } = new();
    public List<TrendPoint> WeeklyTrend { get; set; } = new();
    public List<string> Categories { get; set; } = new();
    public List<int> CategoryPositive { get; set; } = new();
    public List<int> CategoryNegative { get; set; } = new();
    public double OverallSatisfaction { get; set; }
}

public class TrendPoint
{
    public string Label { get; set; } = "";
    public double Value { get; set; }
}

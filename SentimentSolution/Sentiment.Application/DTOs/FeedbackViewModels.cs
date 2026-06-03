namespace Sentiment.Application.DTOs;

public class FeedbackViewModel
{
    public string FeedbackText { get; set; } = "";
    public AnalysisResult? Result { get; set; }
}

public class BatchAnalysisViewModel
{
    public string BatchText { get; set; } = "";
    public List<BatchResult> Results { get; set; } = new();
    public int TotalProcessed { get; set; }
    public int PositiveCount { get; set; }
    public int NegativeCount { get; set; }
    public bool HasResults => Results.Count > 0;
}

public class BatchResult
{
    public int Index { get; set; }
    public string Text { get; set; } = "";
    public string Sentiment { get; set; } = "";
    public double Confidence { get; set; }
    public string SentimentColor { get; set; } = "";
}

public class AnalyticsViewModel
{
    public ChartData Charts { get; set; } = new();
    public string Period { get; set; } = "7d";
    public string Category { get; set; } = "all";
}

public class FeedbackRequest
{
    public string Text { get; set; } = "";
}

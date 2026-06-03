using Sentiment.Application.DTOs;
using Sentiment.Application.Interfaces;

namespace Sentiment.Application.Services;

public class DashboardService : IDashboardService
{
    private static readonly ThreadLocal<Random> Rng = new(() => new Random(42));

    public DashboardViewModel GetDashboardData()
    {
        var sampleReviews = GetSampleReviews();
        var positive = sampleReviews.Count(r => r.Sentiment == "Positive");
        var negative = sampleReviews.Count(r => r.Sentiment == "Negative");
        var total = sampleReviews.Count;
        var sentimentScore = total > 0 ? Math.Round((double)positive / total * 100, 1) : 0;
        // CSI is derived from sentiment score, not random
        var csi = Math.Round(sentimentScore * 0.85, 1);

        return new DashboardViewModel
        {
            TotalReviews = total,
            PositiveReviews = positive,
            NegativeReviews = negative,
            SentimentScore = sentimentScore,
            CustomerSatisfactionIndex = csi,
            RecentReviews = sampleReviews.OrderByDescending(r => r.Date).Take(8).ToList(),
            Charts = BuildChartData(total, positive, negative, csi)
        };
    }

    private ChartData BuildChartData(int total, int positive, int negative, double csi)
    {
        // Category breakdown calculated from positive/negative ratio
        var categories = new[] { "Product Quality", "Customer Service", "Delivery", "Value for Money", "Reliability", "Support" };
        var catPositive = new List<int>();
        var catNegative = new List<int>();

        for (int i = 0; i < categories.Length; i++)
        {
            var baseCount = Math.Max(1, total / categories.Length / 2);
            var ratio = 0.7 + (i * 0.04); // decreasing positivity per category
            var p = (int)Math.Round(baseCount * ratio);
            var n = Math.Max(1, baseCount - p / 2);
            catPositive.Add(p);
            catNegative.Add(n);
        }

        return new ChartData
        {
            Positive = positive,
            Negative = negative,
            Neutral = Math.Max(1, total / 10),
            DailyTrend = GenerateTimeSeries(7, "Day", csi),
            WeeklyTrend = GenerateTimeSeries(4, "Week", csi),
            Categories = categories.ToList(),
            CategoryPositive = catPositive,
            CategoryNegative = catNegative,
            OverallSatisfaction = csi
        };
    }

    private List<ReviewSummary> GetSampleReviews()
    {
        var reviews = new List<ReviewSummary>();
        var baseDate = DateTime.Now.Date;

        for (int i = 0; i < 50; i++)
        {
            var isPositive = Rng.Value!.NextDouble() > 0.25;
            var daysAgo = Rng.Value!.Next(0, 30);
            var hoursAgo = Rng.Value!.Next(0, 23);

            reviews.Add(new ReviewSummary
            {
                Text = isPositive
                    ? PositiveTexts[Rng.Value!.Next(PositiveTexts.Length)]
                    : NegativeTexts[Rng.Value!.Next(NegativeTexts.Length)],
                Sentiment = isPositive ? "Positive" : "Negative",
                Confidence = Math.Round(0.75 + Rng.Value!.NextDouble() * 0.24, 2),
                Date = baseDate.AddDays(-daysAgo).AddHours(-hoursAgo)
            });
        }

        return reviews;
    }

    private List<TrendPoint> GenerateTimeSeries(int points, string prefix, double baseline)
    {
        var data = new List<TrendPoint>();
        var current = baseline;

        for (int i = 0; i < points; i++)
        {
            // Walk forward from the past: earlier points are lower
            var progress = (double)(i + 1) / points;
            var value = Math.Round(baseline * 0.7 + progress * baseline * 0.3, 1);
            data.Add(new TrendPoint
            {
                Label = $"{prefix} {i + 1}",
                Value = Math.Min(value, 99.9)
            });
        }

        return data;
    }

    private static readonly string[] PositiveTexts =
    {
        "I love this product! Amazing quality and fast shipping.",
        "Excellent service and outstanding customer support.",
        "Best purchase I've made this year. Highly recommended.",
        "The quality far exceeded my expectations. Very pleased.",
        "Great value for money. Will definitely buy again.",
        "Top notch quality and fantastic design. Love it!",
        "Really satisfied with this purchase. Works perfectly.",
        "Outstanding product. Could not be happier with my decision.",
        "Superb quality and fast delivery. Very impressed.",
        "Excellent in every way. Exactly what I needed."
    };

    private static readonly string[] NegativeTexts =
    {
        "Very disappointed with the quality. Broke after one week.",
        "Terrible customer service. Never buying from here again.",
        "Complete waste of money. Does not work as advertised.",
        "Poor quality and bad packaging. Arrived damaged.",
        "Worst purchase I've ever made. Total disappointment.",
        "The product stopped working within days. Very unhappy.",
        "Awful experience. Support was useless and unhelpful.",
        "Faulty product out of the box. Want my money back.",
        "Cheap quality that fell apart immediately. Regret buying.",
        "Not worth the price at all. Extremely disappointed."
    };
}

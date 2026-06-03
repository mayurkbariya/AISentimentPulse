using Sentiment.Application.DTOs;
using Sentiment.Application.Interfaces;

namespace Sentiment.Application.Services;

public class InsightsService : IInsightsService
{
    private static readonly List<SampleReview> Reviews = GenerateReviewPool();

    private static List<SampleReview> GenerateReviewPool()
    {
        var pool = new List<SampleReview>();
        var rng = new Random(42); // deterministic seed
        var strengths = new[] { "product quality", "delivery speed", "ease of use", "customer service", "value" };
        var weaknesses = new[] { "battery life", "support wait", "price", "packaging", "features" };

        for (int i = 0; i < 200; i++)
        {
            var mention = rng.NextDouble();
            string category;
            bool isPositive;
            if (mention < 0.50) { category = strengths[rng.Next(strengths.Length)]; isPositive = true; }
            else if (mention < 0.78) { category = strengths[rng.Next(strengths.Length)]; isPositive = rng.NextDouble() < 0.7; }
            else if (mention < 0.92) { category = weaknesses[rng.Next(weaknesses.Length)]; isPositive = rng.NextDouble() < 0.3; }
            else { category = weaknesses[rng.Next(weaknesses.Length)]; isPositive = false; }

            pool.Add(new SampleReview
            {
                Text = isPositive
                    ? $"Great {category}! Exceeded my expectations."
                    : $"{category} needs improvement.",
                Sentiment = isPositive ? "Positive" : "Negative",
                Category = category
            });
        }
        return pool;
    }

    private record SampleReview
    {
        public string Text { get; init; } = "";
        public string Sentiment { get; init; } = "";
        public string Category { get; init; } = "";
    }

    public InsightsViewModel GetInsights()
    {
        var total = Reviews.Count;
        var positiveCount = Reviews.Count(r => r.Sentiment == "Positive");
        var negativeCount = Reviews.Count(r => r.Sentiment == "Negative");
        var overallScore = total > 0 ? Math.Round((double)positiveCount / total * 100, 1) : 0;

        var strengths = new[] { "Product Quality", "Fast Delivery", "Ease of Use", "Customer Service", "Value for Money" };
        var strengthKeys = new[] { "product quality", "delivery speed", "ease of use", "customer service", "value" };
        var weaknessKeys = new[] { "battery life", "support wait", "price", "packaging", "features" };
        var weaknesses = new[] { "Battery Life", "Support Wait Times", "Pricing", "Packaging", "Feature Gaps" };

        var strengthDetails = new List<StrengthDetail>();
        for (int i = 0; i < strengthKeys.Length; i++)
        {
            var catReviews = Reviews.Where(r => r.Category == strengthKeys[i]).ToList();
            var catTotal = catReviews.Count;
            var catPositive = catReviews.Count(r => r.Sentiment == "Positive");
            var pct = catTotal > 0 ? Math.Round((double)catPositive / catTotal * 100, 1) : 0;

            strengthDetails.Add(new StrengthDetail
            {
                Title = strengths[i],
                Description = $"Customers consistently praise {strengthKeys[i]}, with {pct}% positive sentiment across {catTotal} mentions.",
                Percentage = pct,
                Icon = i switch
                {
                    0 => "verified",
                    1 => "local_shipping",
                    2 => "handyman",
                    3 => "support_agent",
                    _ => "savings"
                }
            });
        }

        var weaknessDetails = new List<WeaknessDetail>();
        for (int i = 0; i < weaknessKeys.Length; i++)
        {
            var catReviews = Reviews.Where(r => r.Category == weaknessKeys[i]).ToList();
            var catTotal = catReviews.Count;
            var catNegative = catReviews.Count(r => r.Sentiment == "Negative");
            var pct = catTotal > 0 ? Math.Round((double)catNegative / catTotal * 100, 1) : 0;

            weaknessDetails.Add(new WeaknessDetail
            {
                Title = weaknesses[i],
                Description = $"{pct}% of reviews mentioning {weaknessKeys[i]} are negative, indicating room for improvement.",
                Percentage = pct,
                Icon = i switch
                {
                    0 => "battery_alert",
                    1 => "timer",
                    2 => "money_off",
                    3 => "inventory_2",
                    _ => "construction"
                }
            });
        }

        return new InsightsViewModel
        {
            Strengths = strengths.ToList(),
            StrengthDetails = strengthDetails,
            Weaknesses = weaknesses.ToList(),
            WeaknessDetails = weaknessDetails,
            OverallSentimentScore = overallScore,
            TotalReviews = total,
            PositiveCount = positiveCount,
            NegativeCount = negativeCount
        };
    }
}

using Sentiment.Domain.Entities;
namespace Sentiment.Domain.Interfaces;

/// <summary>
/// Domain interface for ML prediction service. Implementation lives in Infrastructure.
/// </summary>
public interface ISentimentPredictionService
{
    bool IsLoaded { get; }
    void LoadModel(string modelPath);
    SentimentPrediction Predict(string text);
}

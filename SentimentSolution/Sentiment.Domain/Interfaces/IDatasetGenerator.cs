namespace Sentiment.Domain.Interfaces;

/// <summary>
/// Domain interface for generating training datasets.
/// Implementation lives in the Trainer project.
/// </summary>
public interface IDatasetGenerator
{
    List<(string Text, bool IsPositive)> Generate(int targetCount = 10000);
}

using Microsoft.ML;
using Sentiment.Domain.Entities;
using Sentiment.Domain.Interfaces;

namespace Sentiment.Infrastructure.ML;

public class SentimentPredictionService : ISentimentPredictionService
{
    private MLContext? _mlContext;
    private ITransformer? _model;
    private PredictionEngine<SentimentDataRaw, SentimentPrediction>? _predictionEngine;

    public bool IsLoaded => _model != null;

    public void LoadModel(string modelPath)
    {
        _mlContext = new MLContext(seed: 1);
        _mlContext.ComponentCatalog.RegisterAssembly(typeof(LabelMappingFactory).Assembly);
        _model = _mlContext.Model.Load(modelPath, out _);
        _predictionEngine = _mlContext.Model.CreatePredictionEngine<SentimentDataRaw, SentimentPrediction>(_model);
    }

    public SentimentPrediction Predict(string text)
    {
        if (_predictionEngine == null)
        {
            return new SentimentPrediction
            {
                PredictedLabel = false,
                Probability = 0f,
                Score = 0f
            };
        }

        return _predictionEngine.Predict(new SentimentDataRaw { Text = text });
    }
}

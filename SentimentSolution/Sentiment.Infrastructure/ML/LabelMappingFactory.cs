using System;
using Microsoft.ML.Transforms;
using Sentiment.Domain.Entities;

namespace Sentiment.Infrastructure.ML;

[CustomMappingFactoryAttribute("LabelMapping")]
public class LabelMappingFactory : CustomMappingFactory<SentimentDataRaw, SentimentData>
{
    public static void CustomAction(SentimentDataRaw input, SentimentData output)
    {
        output.Sentiment = input.Label == "Positive";
        output.SentimentText = input.Text;
    }

    public override Action<SentimentDataRaw, SentimentData> GetMapping()
    {
        return CustomAction;
    }
}

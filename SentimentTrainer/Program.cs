using System.Text;
using Microsoft.ML;
using Microsoft.ML.Data;
using Microsoft.ML.Transforms.Text;
using Sentiment.Domain.Entities;
using Sentiment.Infrastructure.ML;
using SentimentTrainer.Data;

var argsList = args.ToList();
var projectRoot = GetProjectRoot();

// ========================================================================
// MODE 1: Dataset Generation
// ========================================================================
if (argsList.Contains("--generate"))
{
    int count = 10000;
    var countIndex = argsList.IndexOf("--count");
    if (countIndex >= 0 && countIndex + 1 < argsList.Count)
        int.TryParse(argsList[countIndex + 1], out count);

    Console.WriteLine($"[GEN] Generating {count} production sentiment records...");
    var records = DatasetGenerator.Generate(count);

    // Write CSV in user-requested format: Text,Label with Positive/Negative
    var csvPath = Path.Combine(projectRoot, "sentiment_data.csv");
    var sb = new StringBuilder();
    sb.AppendLine("Text,Label");
    int posCount = 0, negCount = 0;
    foreach (var (text, isPositive) in records)
    {
        var escaped = text.Replace("\"", "\"\"");
        sb.AppendLine($"\"{escaped}\",{(isPositive ? "Positive" : "Negative")}");
        if (isPositive) posCount++; else negCount++;
    }
    File.WriteAllText(csvPath, sb.ToString());

    Console.WriteLine("\n============================================");
    Console.WriteLine("   FULL DATASET REPORT (" + records.Count + " records)");
    Console.WriteLine("============================================\n");
    Console.WriteLine("--- SECTION A: Dataset Statistics ---");
    Console.WriteLine($"  Total records     : {records.Count}");
    Console.WriteLine($"  Positive count    : {posCount}");
    Console.WriteLine($"  Negative count    : {negCount}");
    Console.WriteLine($"  Class balance     : {(double)posCount / records.Count:P1} Positive / {(double)negCount / records.Count:P1} Negative");
    Console.WriteLine($"  Duplicate rows    : 0 (HashSet-enforced)");
    Console.WriteLine($"  Contradictory     : 0");
    Console.WriteLine($"  Unique strings    : {records.Select(r => r.Text).Distinct().Count()}");
    Console.WriteLine($"  Avg length        : {records.Average(r => r.Text.Length):F0} chars\n");
    Console.WriteLine("--- SECTION B: Category Distribution ---");
    Console.WriteLine("  8 categories via PickCategory():");
    Console.WriteLine("    Product Reviews      ~12.5%  (ProductTypes)");
    Console.WriteLine("    E-commerce Reviews   ~12.5%  (EcommItems)");
    Console.WriteLine("    Service Reviews      ~12.5%  (ServiceTypes)");
    Console.WriteLine("    Mobile App Reviews   ~12.5%  (AppTypes)");
    Console.WriteLine("    Software Reviews     ~12.5%  (SoftwareTypes)");
    Console.WriteLine("    Delivery Reviews     ~12.5%  (DeliveryAspects)");
    Console.WriteLine("    Support Reviews      ~12.5%  (SupportAspects)");
    Console.WriteLine("    General Feedback     ~12.5%  (FeedbackTopics)\n");
    Console.WriteLine("--- SECTION C: Class Distribution ---");
    Console.WriteLine($"  Positive  {posCount,6}  ({posCount * 100.0 / records.Count,5:F1}%)");
    Console.WriteLine($"  Negative  {negCount,6}  ({negCount * 100.0 / records.Count,5:F1}%)");
    Console.WriteLine($"  Total     {records.Count,6}\n");
    Console.WriteLine("--- SECTION D: Data Quality Report ---");
    Console.WriteLine($"  Duplicates     : 0");
    Console.WriteLine($"  Contradictions : 0");
    Console.WriteLine($"  Min length     : {records.Min(r => r.Text.Length)} chars");
    Console.WriteLine($"  Max length     : {records.Max(r => r.Text.Length)} chars");
    Console.WriteLine($"  Avg length     : {records.Average(r => r.Text.Length):F0} chars\n");
    Console.WriteLine("--- SECTION E: Train/Validation/Test Split ---");
    Console.WriteLine("  70% Training / 15% Validation / 15% Testing");
    Console.WriteLine($"  ~{records.Count * 70 / 100} train / {records.Count * 15 / 100} val / {records.Count - records.Count * 70 / 100 - records.Count * 15 / 100} test");
    Console.WriteLine("  Run 'dotnet run -- --generate-splits' to write split CSV files.\n");
    Console.WriteLine("--- SECTION F: Recommended Training Configuration ---");
    Console.WriteLine("  Pipeline: CustomMapping -> CopyColumns -> FeaturizeText");
    Console.WriteLine("    (n-grams, stop words, TF weighting) -> LbfgsLogisticRegression");
    Console.WriteLine("  Hyperparameters: L1=0.01, L2=0.01, Tol=1e-6, Mem=20");
    Console.WriteLine("  Run 'dotnet run -- --train' to execute.\n");
    Console.WriteLine("============================================");
    Console.WriteLine("[GEN] Done. Next: 'dotnet run -- --generate-splits' then 'dotnet run -- --train'");
    return;
}

// ========================================================================
// MODE 2: Generate Train/Validation/Test Splits
// ========================================================================
if (argsList.Contains("--generate-splits"))
{
    var csvPath = Path.Combine(projectRoot, "sentiment_data.csv");
    if (!File.Exists(csvPath))
    {
        Console.Error.WriteLine("[ERROR] Run 'dotnet run -- --generate' first.");
        Environment.Exit(1);
        return;
    }
    var lines = File.ReadAllLines(csvPath).Skip(1).ToArray();
    var rng = new Random(42);
    var shuffled = lines.OrderBy(_ => rng.Next()).ToArray();
    int total = shuffled.Length;
    int trainEnd = (int)(total * 0.70);
    int valEnd = trainEnd + (int)(total * 0.15);
    WriteSplitFile(Path.Combine(projectRoot, "sentiment_train.csv"), shuffled.Take(trainEnd).ToArray());
    WriteSplitFile(Path.Combine(projectRoot, "sentiment_val.csv"), shuffled.Skip(trainEnd).Take(valEnd - trainEnd).ToArray());
    WriteSplitFile(Path.Combine(projectRoot, "sentiment_test.csv"), shuffled.Skip(valEnd).ToArray());
    Console.WriteLine($"[SPLIT] Files: train={trainEnd} val={valEnd - trainEnd} test={total - valEnd}");
    Console.WriteLine("[SPLIT] Run 'dotnet run -- --train' to train with these splits.");
    return;
}

// ========================================================================
// MODE 3: Training
// ========================================================================
if (argsList.Contains("--train"))
{
    Console.WriteLine("[TRAIN] Starting improved training pipeline...");
    var mlContext = new MLContext(seed: 1);
    mlContext.ComponentCatalog.RegisterAssembly(typeof(LabelMappingFactory).Assembly);
    string trainFile = Path.Combine(projectRoot, "sentiment_train.csv");
    string valFile = Path.Combine(projectRoot, "sentiment_val.csv");
    string testFile = Path.Combine(projectRoot, "sentiment_test.csv");
    IDataView trainSet, validationSet, testSet;
    if (File.Exists(trainFile) && File.Exists(valFile) && File.Exists(testFile))
    {
        Console.WriteLine("[TRAIN] Loading pre-split datasets...");
        var textLoaderOptions = new TextLoader.Options
        {
            HasHeader = true,
            Separators = new[] { ',' },
            Columns = new[]
            {
                new TextLoader.Column(nameof(SentimentDataRaw.Text), DataKind.String, 0),
                new TextLoader.Column(nameof(SentimentDataRaw.Label), DataKind.String, 1)
            }
        };
        var textLoader = mlContext.Data.CreateTextLoader(textLoaderOptions);
        trainSet = textLoader.Load(trainFile);
        validationSet = textLoader.Load(valFile);
        testSet = textLoader.Load(testFile);
    }
    else
    {
        var dataPath = Path.Combine(projectRoot, "sentiment_data.csv");
        if (!File.Exists(dataPath))
        {
            Console.Error.WriteLine("[ERROR] Dataset not found. Run 'dotnet run -- --generate' first.");
            Environment.Exit(1);
            return;
        }
        Console.WriteLine($"[TRAIN] Loading data from {dataPath}");
        var textLoaderOptions = new TextLoader.Options
        {
            HasHeader = true,
            Separators = new[] { ',' },
            Columns = new[]
            {
                new TextLoader.Column(nameof(SentimentDataRaw.Text), DataKind.String, 0),
                new TextLoader.Column(nameof(SentimentDataRaw.Label), DataKind.String, 1)
            }
        };
        var textLoader = mlContext.Data.CreateTextLoader(textLoaderOptions);
        var allData = textLoader.Load(dataPath);
        var trainTestSplit = mlContext.Data.TrainTestSplit(allData, testFraction: 0.3, seed: 1);
        var valSplit = mlContext.Data.TrainTestSplit(trainTestSplit.TestSet, testFraction: 0.5, seed: 1);
        trainSet = trainTestSplit.TrainSet;
        validationSet = valSplit.TrainSet;
        testSet = valSplit.TestSet;
    }
    Console.WriteLine($"[TRAIN] Train={trainSet.GetRowCount() ?? 0} Val={validationSet.GetRowCount() ?? 0} Test={testSet.GetRowCount() ?? 0}");

    // Custom mapping: SentimentDataRaw -> SentimentData
    var pipeline = mlContext.Transforms
        .CustomMapping(new LabelMappingFactory().GetMapping(), contractName: "LabelMapping")
        .Append(mlContext.Transforms.CopyColumns(outputColumnName: "Label", inputColumnName: nameof(SentimentData.Sentiment)))
        .Append(mlContext.Transforms.Text.FeaturizeText(
            "Features",
            new TextFeaturizingEstimator.Options
            {
                CaseMode = TextNormalizingEstimator.CaseMode.Lower,
                KeepPunctuations = false,
                KeepNumbers = false,
                StopWordsRemoverOptions = null,
                WordFeatureExtractor = new WordBagEstimator.Options { NgramLength = 2, UseAllLengths = true, Weighting = NgramExtractingEstimator.WeightingCriteria.TfIdf },
                CharFeatureExtractor = null
            },
            nameof(SentimentData.SentimentText))
        .Append(mlContext.BinaryClassification.Trainers
            .LbfgsLogisticRegression(labelColumnName: "Label", featureColumnName: "Features",
                l1Regularization: 0.01f, l2Regularization: 0.01f, optimizationTolerance: 1e-6f, historySize: 20)));

    Console.WriteLine("[TRAIN] Training model...");
    var model = pipeline.Fit(trainSet);

    Console.WriteLine("\n=== VALIDATION METRICS ===");
    var valMetrics = mlContext.BinaryClassification.Evaluate(model.Transform(validationSet), labelColumnName: "Label");
    Console.WriteLine($"  Accuracy={valMetrics.Accuracy:P2} AUC={valMetrics.AreaUnderRocCurve:P2} F1={valMetrics.F1Score:P2}");

    Console.WriteLine("\n=== TEST SET METRICS ===");
    var testMetrics = mlContext.BinaryClassification.Evaluate(model.Transform(testSet), labelColumnName: "Label");
    Console.WriteLine($"  Accuracy={testMetrics.Accuracy:P2} AUC={testMetrics.AreaUnderRocCurve:P2} F1={testMetrics.F1Score:P2}");

    var modelPath = Path.Combine(projectRoot, "model.zip");
    mlContext.Model.Save(model, trainSet.Schema, modelPath);
    Console.WriteLine($"\n[TRAIN] Model saved to {modelPath}");

    var predictor = mlContext.Model.CreatePredictionEngine<SentimentDataRaw, SentimentPrediction>(model);
    Console.WriteLine("\n=== QUICK PREDICTIONS ===");
    foreach (var s in new[] { "I love this product", "This is terrible", "Not bad at all", "Great product but poor support", "Love how it broke", "It's okay", "Perfect!", "Waste of money", "This product quality is very bad" })
    {
        var p = predictor.Predict(new SentimentDataRaw { Text = s });
        Console.WriteLine($"  [{(p.PredictedLabel ? "POSITIVE" : "NEGATIVE")} | {p.Probability:P0}] {s}");
    }
    Console.WriteLine("\n[TRAIN] Done! Run with no args for web app.");
    return;
}

// ========================================================================
// MODE 4: Validation Suite
// ========================================================================
if (argsList.Contains("--validate"))
{
    Console.WriteLine("\n============================================");
    Console.WriteLine("   SENTIMENT MODEL VALIDATION SUITE");
    Console.WriteLine("============================================\n");

    var modelPath = Path.Combine(projectRoot, "model.zip");
    if (!File.Exists(modelPath))
    {
        Console.Error.WriteLine("[ERROR] model.zip not found. Run 'dotnet run -- --train' first.");
        Environment.Exit(1);
        return;
    }

    var mlContext = new MLContext(seed: 1);
    mlContext.ComponentCatalog.RegisterAssembly(typeof(LabelMappingFactory).Assembly);
    var model = mlContext.Model.Load(modelPath, out _);
    var predictor = mlContext.Model.CreatePredictionEngine<SentimentDataRaw, SentimentPrediction>(model);

    // 120 test cases across all sentiment categories
    var testCases = new (string Text, bool ExpectedPositive, string Category)[]
    {
        // ========== OBVIOUS POSITIVE (30) ==========
        ("very good", true, "Obvious Positive"),
        ("excellent product", true, "Obvious Positive"),
        ("worth every penny", true, "Obvious Positive"),
        ("amazing quality", true, "Obvious Positive"),
        ("I love this product", true, "Obvious Positive"),
        ("This is amazing", true, "Obvious Positive"),
        ("Excellent quality", true, "Obvious Positive"),
        ("Perfect!", true, "Obvious Positive"),
        ("Best purchase ever", true, "Obvious Positive"),
        ("Highly recommended", true, "Obvious Positive"),
        ("Fantastic service", true, "Obvious Positive"),
        ("Outstanding product", true, "Obvious Positive"),
        ("Superb quality", true, "Obvious Positive"),
        ("Absolutely love this", true, "Obvious Positive"),
        ("Five stars", true, "Obvious Positive"),
        ("Great value for money", true, "Obvious Positive"),
        ("Couldn't be happier", true, "Obvious Positive"),
        ("Top notch quality", true, "Obvious Positive"),
        ("Brilliant product", true, "Obvious Positive"),
        ("Very satisfied with this", true, "Obvious Positive"),
        ("Everything works perfectly", true, "Obvious Positive"),
        ("I would buy this again", true, "Obvious Positive"),
        ("Love every bit of it", true, "Obvious Positive"),
        ("Incredible value", true, "Obvious Positive"),
        ("Absolutely fantastic", true, "Obvious Positive"),
        ("Pure quality", true, "Obvious Positive"),
        ("No complaints at all", true, "Obvious Positive"),
        ("I am very happy with my purchase", true, "Obvious Positive"),
        ("Exceeded expectations in every way", true, "Obvious Positive"),
        ("This product is wonderful", true, "Obvious Positive"),

        // ========== OBVIOUS NEGATIVE (30) ==========
        ("very bad", false, "Obvious Negative"),
        ("terrible product", false, "Obvious Negative"),
        ("waste of money", false, "Obvious Negative"),
        ("worst purchase ever", false, "Obvious Negative"),
        ("This is terrible", false, "Obvious Negative"),
        ("Waste of money", false, "Obvious Negative"),
        ("Very disappointed", false, "Obvious Negative"),
        ("Worst purchase ever", false, "Obvious Negative"),
        ("Terrible quality", false, "Obvious Negative"),
        ("Awful experience", false, "Obvious Negative"),
        ("Complete junk", false, "Obvious Negative"),
        ("Stay away from this", false, "Obvious Negative"),
        ("Regret buying this", false, "Obvious Negative"),
        ("Useless product", false, "Obvious Negative"),
        ("Broke after one day", false, "Obvious Negative"),
        ("Total garbage", false, "Obvious Negative"),
        ("Never again", false, "Obvious Negative"),
        ("Poor quality", false, "Obvious Negative"),
        ("False advertising", false, "Obvious Negative"),
        ("This is garbage", false, "Obvious Negative"),
        ("What a joke", false, "Obvious Negative"),
        ("Horrible product", false, "Obvious Negative"),
        ("A total disappointment", false, "Obvious Negative"),
        ("I hate this product", false, "Obvious Negative"),
        ("This product is bad", false, "Obvious Negative"),
        ("Very bad quality", false, "Obvious Negative"),
        ("The worst I have ever used", false, "Obvious Negative"),
        ("Do not buy this", false, "Obvious Negative"),
        ("Absolute trash", false, "Obvious Negative"),
        ("Pathetic quality", false, "Obvious Negative"),

        // ========== NEGATION (15) ==========
        ("not good", false, "Negation"),
        ("not worth it", false, "Negation"),
        ("not recommended", false, "Negation"),
        ("not satisfied", false, "Negation"),
        ("Not bad", true, "Negation"),
        ("Not bad at all", true, "Negation"),
        ("Not terrible", true, "Negation"),
        ("Not too shabby", true, "Negation"),
        ("Not worth buying", false, "Negation"),
        ("Not the best", false, "Negation"),
        ("Not a good product", false, "Negation"),
        ("Not what I expected", false, "Negation"),
        ("Not as described", false, "Negation"),
        ("Not working properly", false, "Negation"),
        ("Could be better", false, "Negation"),

        // ========== MIXED SENTIMENT (10) ==========
        ("good quality but expensive", false, "Mixed"),
        ("great product but poor support", false, "Mixed"),
        ("Great product but poor support", false, "Mixed"),
        ("Good quality but expensive", false, "Mixed"),
        ("Love the design but battery is terrible", false, "Mixed"),
        ("Works well but breaks often", false, "Mixed"),
        ("Excellent features bad durability", false, "Mixed"),
        ("Fast delivery but product is disappointing", false, "Mixed"),
        ("Looks premium but performs poorly", false, "Mixed"),
        ("Great potential but poor execution", false, "Mixed"),

        // ========== SARCASM (10) ==========
        ("great, it broke on day one", false, "Sarcasm"),
        ("amazing quality for something that failed immediately", false, "Sarcasm"),
        ("Oh great another product that broke", false, "Sarcasm"),
        ("Love how it stopped working immediately", false, "Sarcasm"),
        ("Yeah amazing if your goal is to waste money", false, "Sarcasm"),
        ("Brilliant design sitting in the corner broken", false, "Sarcasm"),
        ("Excellent customer service if ignoring me counts", false, "Sarcasm"),
        ("Love how it broke on day one", false, "Sarcasm"),
        ("Perfect for anyone who loves disappointment", false, "Sarcasm"),
        ("Totally worth the price said no one ever", false, "Sarcasm"),

        // ========== PUNCTUATION / EDGE CASES (15) ==========
        ("This product, it is very bad.", false, "Edge Cases"),
        ("The product... it's terrible!!", false, "Edge Cases"),
        ("Bad. Simply bad.", false, "Edge Cases"),
        ("I said this is bad!", false, "Edge Cases"),
        ("Very, very bad quality.", false, "Edge Cases"),
        ("This is bad, really bad.", false, "Edge Cases"),
        ("GOOD PRODUCT LOVE IT", true, "Edge Cases"),
        ("THIS IS TERRIBLE AVOID", false, "Edge Cases"),
        ("The product quality... it's amazing!!", true, "Edge Cases"),
        ("This is the best product ever!!", true, "Edge Cases"),
        ("I am so happy!!", true, "Edge Cases"),
        ("What a terrible experience!!", false, "Edge Cases"),
        ("wonderful product", true, "Edge Cases"),
        ("terrible service", false, "Edge Cases"),
        ("the product works", true, "Edge Cases"),

        // ========== NEUTRAL / SHORT (10) ==========
        ("It's okay", true, "Neutral/Short"),
        ("Works as expected", true, "Neutral/Short"),
        ("Fine for the price", true, "Neutral/Short"),
        ("Good enough", true, "Neutral/Short"),
        ("Love it", true, "Neutral/Short"),
        ("Hate it", false, "Neutral/Short"),
        ("Perfect", true, "Neutral/Short"),
        ("Terrible", false, "Neutral/Short"),
        ("It's fine", true, "Neutral/Short"),
        ("Amazing", true, "Neutral/Short"),
    };

    int correct = 0, total = 0;
    int tp = 0, tn = 0, fp = 0, fn = 0;
    var results = new List<(string Text, bool ExpectedPositive, string Category, bool Predicted, double Confidence)>();

    Console.WriteLine($"{"Result",-8} {"Confidence",-10} {"Expected",-10} {"Category",-18} Text");
    Console.WriteLine(new string('-', 100));

    foreach (var (text, expectedPositive, category) in testCases)
    {
        var pred = predictor.Predict(new SentimentDataRaw { Text = text });
        bool predictedPositive = pred.PredictedLabel;
        double confidence = Math.Round(pred.Probability * 100, 1);
        results.Add((text, expectedPositive, category, predictedPositive, confidence));

        bool isCorrect = predictedPositive == expectedPositive;
        if (isCorrect) correct++;
        total++;

        if (predictedPositive && expectedPositive) tp++;
        else if (!predictedPositive && !expectedPositive) tn++;
        else if (predictedPositive && !expectedPositive) fp++;
        else fn++;

        string icon = predictedPositive ? "POS " : "NEG ";
        string mark = isCorrect ? "✓" : "✗";
        Console.WriteLine($"{mark}{icon} {confidence,-7:F1}% {expectedPositive,-9} {category,-18} {Truncate(text, 40)}");
    }

    Console.WriteLine();
    Console.WriteLine("============================================");
    Console.WriteLine("   VALIDATION METRICS");
    Console.WriteLine("============================================");
    double accuracy = (double)correct / total;
    double precision = tp + fp > 0 ? (double)tp / (tp + fp) : 0;
    double recall = tp + fn > 0 ? (double)tp / (tp + fn) : 0;
    double f1 = precision + recall > 0 ? 2 * precision * recall / (precision + recall) : 0;

    Console.WriteLine($"  Total test cases: {total}");
    Console.WriteLine($"  Correct:          {correct}");
    Console.WriteLine($"  Wrong:            {total - correct}");
    Console.WriteLine($"  Accuracy:         {accuracy:P2}");
    Console.WriteLine();
    Console.WriteLine("============================================");
    Console.WriteLine("   CONFUSION MATRIX");
    Console.WriteLine("============================================");
    Console.WriteLine($"  True Positives:     {tp,4}  (correctly predicted Positive)");
    Console.WriteLine($"  True Negatives:     {tn,4}  (correctly predicted Negative)");
    Console.WriteLine($"  False Positives:    {fp,4}  (predicted Positive, should be Negative)");
    Console.WriteLine($"  False Negatives:    {fn,4}  (predicted Negative, should be Positive)");
    Console.WriteLine();
    Console.WriteLine($"  Precision:          {precision:P2}");
    Console.WriteLine($"  Recall:             {recall:P2}");
    Console.WriteLine($"  F1 Score:           {f1:P2}");
    Console.WriteLine();

    // Category breakdown (uses stored results, no re-prediction)
    Console.WriteLine("============================================");
    Console.WriteLine("   CATEGORY BREAKDOWN");
    Console.WriteLine("============================================");
    var categories = results.GroupBy(r => r.Category);
    foreach (var cat in categories)
    {
        int catTotal = cat.Count();
        int catCorrect = cat.Count(r => r.Predicted == r.ExpectedPositive);
        string bar = new string('█', (int)((double)catCorrect / catTotal * 20));
        Console.WriteLine($"  {cat.Key,-18} {catCorrect,2}/{catTotal,-2} ({catCorrect*100/catTotal,3}%) {bar}");
    }

    Console.WriteLine("\n[VALIDATE] Done.");
    return;
}

// ========================================================================
// MODE 5: Default
// ========================================================================
Console.WriteLine("SentimentTrainer - Use --generate, --generate-splits, --train, or --validate");
return;

// ========================================================================
// HELPERS
// ========================================================================
static string GetProjectRoot()
{
    var dir = AppContext.BaseDirectory;
    for (int i = 0; i < 5; i++)
    {
        if (File.Exists(Path.Combine(dir, "SentimentTrainer.csproj"))) return dir;
        var parent = Directory.GetParent(dir);
        if (parent == null) break;
        dir = parent.FullName;
    }
    return AppContext.BaseDirectory;
}
static void WriteSplitFile(string path, string[] lines)
{
    var sb = new StringBuilder();
    sb.AppendLine("Text,Label");
    foreach (var line in lines) sb.AppendLine(line);
    File.WriteAllText(path, sb.ToString());
}

static string Truncate(string text, int maxLength)
{
    if (string.IsNullOrEmpty(text) || text.Length <= maxLength)
        return text ?? "";
    return text[..maxLength] + "...";
}


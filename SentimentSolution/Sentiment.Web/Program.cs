using Sentiment.Domain.Interfaces;
using Sentiment.Infrastructure.DI;
using Sentiment.Infrastructure.ML;

var builder = WebApplication.CreateBuilder(args);

// Register all Clean Architecture services
builder.Services.AddControllersWithViews();
builder.Services.AddSentimentApplication();

// Model loading at startup
var app = builder.Build();
if (!app.Environment.IsDevelopment()) { app.UseExceptionHandler("/Home/Error"); app.UseHsts(); }
app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthorization();
app.MapControllerRoute(name: "default", pattern: "{controller=Home}/{action=Index}/{id?}");

var modelPath = Path.Combine(app.Environment.ContentRootPath, "model.zip");
if (File.Exists(modelPath))
{
    var predictionService = app.Services.GetRequiredService<ISentimentPredictionService>();
    predictionService.LoadModel(modelPath);
    Console.WriteLine("[OK] Model loaded from model.zip");
}
else
{
    Console.WriteLine("[WARN] model.zip not found. Run the Trainer project first.");
}

app.Run();

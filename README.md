# SentimentPulse

An enterprise-grade customer feedback analytics platform featuring real-time AI-powered sentiment analysis, batch processing pipelines, and a decision-support dashboard powered by ML.NET and ASP.NET Core.

## Business Problem

In today's fast-paced digital economy, organizations receive vast amounts of customer feedback across multiple channels. Manually triaging, analyzing, and prioritizing this feedback is highly inefficient and prone to human error. Without automated classification, critical complaints can remain unaddressed, leading to customer churn, brand damage, and missed marketing opportunities for positive sentiment. 

## Solution Overview

SentimentPulse automates customer feedback triaging by embedding a machine learning pipeline directly into a web-based management platform. The application provides real-time single-text analysis, high-throughput batch processing, and executive dashboard metrics. By instantly classifying feedback, determining confidence levels, and scoring business risks, the system empowers customer support and marketing teams to make data-driven decisions with minimal latency.

## Key Features

* **Real-Time Sentiment Analysis:** Instantly analyzes single feedback entries using the loaded machine learning model, generating immediate classifications.
* **Product Feedback Classification:** Categorizes customer statements into Positive or Negative classes based on trained natural language patterns.
* **Sentiment Confidence Scoring:** Provides mathematically calibrated confidence levels (0-100%) for all classifications.
* **Batch Feedback Processing:** Enables bulk processing of multiple feedback lines in a single operation, with support for exporting analysis results to CSV.
* **Analytics Dashboard:** Integrates multiple visualization modules displaying key performance indicators, satisfaction scores, and daily sentiment trends.
* **Trend Analysis:** Tracks sentiment trajectory over time to measure customer satisfaction changes.
* **Business Insights Generation:** Automatically identifies category-level strengths (e.g., product quality, delivery speed) and weaknesses to support strategic decisions.
* **ML.NET Model Integration:** Employs an optimized L-BFGS Logistic Regression model trained on text-featurized feedback datasets.
* **Interactive Charts:** Features custom visualizations powered by Chart.js for doughnut, line, and bar chart breakdowns.
* **Responsive Dashboard:** Built on a modern CSS grid layout to provide seamless desktop and mobile administrative experiences.

## Business Workflow

```
Customer Feedback
    │
    ▼
Sentiment Analysis (ML.NET Inference Engine)
    │
    ▼
Classification (Positive / Negative Tagging & Confidence Scoring)
    │
    ▼
Analytics (Chart.js Aggregation & Trend Tracking)
    │
    ▼
Insights (Strength & Weakness Mapping, Risk Assessment)
    │
    ▼
Business Decision Support (Targeted Marketing & Critical Risk Triage)
```

## System Architecture

The solution is designed using clean architecture principles, ensuring separation of concerns, testability, and maintainability:

* **Domain Layer (`Sentiment.Domain`):** Contains enterprise business entities (such as data schemas for raw and mapped feedback records) and abstraction contracts.
* **Application Layer (`Sentiment.Application`):** Coordinates core business logic. It handles processing pipelines, analytical aggregations, and business logic execution.
* **Infrastructure Layer (`Sentiment.Infrastructure`):** Manages external dependencies, specifically the ML.NET prediction engine, model loading routines, and assembly registrations.
* **Presentation Layer (`Sentiment.Web`):** A responsive ASP.NET Core MVC interface containing controllers, razor views, CSS design systems, and client-side AJAX routines.

## Technology Stack

* **Backend Platform:** .NET 8.0
* **Framework:** ASP.NET Core MVC
* **Machine Learning Engine:** ML.NET
* **Language:** C#
* **Styling & UI:** Bootstrap 5 & Vanilla CSS Variables
* **Visualization:** Chart.js
* **Client Scripting:** Modern ES6 JavaScript

## Machine Learning Pipeline

The ML pipeline is built on a structured processing sequence to convert unstructured text into accurate classification metrics:

1. **Data Processing:** Evaluates text labels and maps raw strings into boolean labels (Positive = `true`, Negative = `false`) via a custom assembly mapping factory (`LabelMappingFactory`).
2. **Feature Engineering:** Featurizes text data using n-gram extraction (lengths up to 2), TF-IDF weighting, and lowercase normalization, discarding punctuation and numbers to reduce feature dimensionality.
3. **Model Training:** Trains an `LbfgsLogisticRegression` classifier with L1 and L2 regularization parameters tuned to prevent overfitting.
4. **Prediction Workflow:** Instantiates a thread-safe `PredictionEngine` to perform online inference on incoming feedback payloads.
5. **Confidence Scoring:** Calibrates confidence percentages (`isPositive ? Probability : 1 - Probability`) to represent actual classification strength.

## Dashboard Modules

* **Executive Dashboard:** Displays macro indicators including overall customer satisfaction gauge, total processed reviews, positive/negative distribution, and satisfaction trends.
* **Feedback Analysis:** Provides a real-time, interactive environment to evaluate individual feedback entries, showing immediate risk profiles and recommendations.
* **Batch Processing:** Handles bulk imports, processes text lines in parallel, aggregates statistics, and provides structured downloads.
* **Analytics:** Features categorized breakdowns of customer satisfaction indicators, comparative charts, and line trend indicators.
* **Insights:** Highlights top business strengths and critical operational weaknesses through automated analysis.

## Screenshots

### Dashboard

![Dashboard](SentimentSolution/Sentiment.Web/wwwroot/Photos/dashboard.png)

### Feedback Analysis
![Feedback Analysis](SentimentSolution/Sentiment.Web/wwwroot/Photos/analyze-feedback-Positive.png)

![Feedback Analysis](SentimentSolution/Sentiment.Web/wwwroot/Photos/analyze-feedback-Negative.png)

### Analytics

![Analytics](SentimentSolution/Sentiment.Web/wwwroot/Photos/analytics.png)

### Insights

![Insights](SentimentSolution/Sentiment.Web/wwwroot/Photos/insights.png)

## Project Structure

```
SentimentProject
├── SentimentSolution/
│   ├── Sentiment.Domain/
│   │   ├── Entities/
│   │   └── Interfaces/
│   ├── Sentiment.Application/
│   │   ├── DTOs/
│   │   ├── Interfaces/
│   │   └── Services/
│   ├── Sentiment.Infrastructure/
│   │   ├── DI/
│   │   └── ML/
│   ├── Sentiment.Web/
│   │   ├── Controllers/
│   │   ├── Views/
│   │   └── wwwroot/
│   ├── Sentiment.Tests/
│   └── SentimentSolution.slnx
└── SentimentTrainer/
    ├── Data/
    ├── Evaluation/
    ├── Models/
    ├── Training/
    └── Program.cs
```

## Getting Started

Ensure the .NET 10 SDK is installed on your local environment before proceeding.

### 1. Build and Train Model

Navigate to the `SentimentTrainer` directory to generate datasets and train the classification model:

```bash
cd SentimentTrainer
dotnet run -- --generate
dotnet run -- --generate-splits
dotnet run -- --train
```

This will output `model.zip` to the directory. Copy or ensure it is located in the presentation directory (`Sentiment.Web/model.zip`) to load it during startup.

### 2. Run Application

Navigate to the solution directory to build and run the web platform:

```bash
cd ../SentimentSolution
dotnet restore
dotnet build
dotnet run --project Sentiment.Web
```

Open your browser and navigate to `https://localhost:53126` or `http://localhost:53127` to access the application.



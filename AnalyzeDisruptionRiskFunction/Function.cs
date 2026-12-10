using System.Text.Json;
using Amazon.DynamoDBv2;
using Amazon.DynamoDBv2.DocumentModel;
using Amazon.Lambda.Core;
using Amazon.Lambda.SQSEvents;
using Amazon.SimpleNotificationService;
using Amazon.SimpleNotificationService.Model;
using Document = Amazon.DynamoDBv2.DocumentModel.Document;

[assembly: LambdaSerializer(typeof(Amazon.Lambda.Serialization.SystemTextJson.DefaultLambdaJsonSerializer))]

namespace AnalyzeDisruptionRiskFunction;

public class Function
{
    private readonly IAmazonDynamoDB _dynamoDb;
    private readonly IAmazonSimpleNotificationService _sns;

    public Function()
    {
        _dynamoDb = new AmazonDynamoDBClient();
        _sns = new AmazonSimpleNotificationServiceClient();
    }

    public async Task FunctionHandler(SQSEvent sqsEvent, ILambdaContext context)
    {
        var tableName = Environment.GetEnvironmentVariable("TABLE_NAME");
        var snsTopicArn = Environment.GetEnvironmentVariable("SNS_TOPIC_ARN");

        foreach (var record in sqsEvent.Records)
        {
            var productionEvent = JsonSerializer.Deserialize<ProductionEvent>(record.Body);

            if (productionEvent == null)
                continue;

            var riskLevel = "LOW";
            var message = "No disruption detected";

            if (productionEvent.QuantityUsed > productionEvent.ExpectedThreshold)
            {
                riskLevel = "HIGH";
                message = "Material consumption exceeded threshold";
            }
            else if (productionEvent.QuantityUsed >= productionEvent.ExpectedThreshold * 0.8)
            {
                riskLevel = "MEDIUM";
                message = "Material consumption is approaching threshold";
            }

            var disruptionRecord = new DisruptionRecord
            {
                DisruptionId = Guid.NewGuid().ToString(),
                PlantId = productionEvent.PlantId,
                MaterialId = productionEvent.MaterialId,
                EventType = productionEvent.EventType,
                QuantityUsed = productionEvent.QuantityUsed,
                ExpectedThreshold = productionEvent.ExpectedThreshold,
                RiskLevel = riskLevel,
                Message = message,
                Timestamp = DateTime.UtcNow.ToString("o")
            };

            var table = Table.LoadTable(_dynamoDb, tableName);

            var document = new Document
            {
                ["DisruptionId"] = disruptionRecord.DisruptionId,
                ["PlantId"] = disruptionRecord.PlantId,
                ["MaterialId"] = disruptionRecord.MaterialId,
                ["EventType"] = disruptionRecord.EventType,
                ["QuantityUsed"] = disruptionRecord.QuantityUsed,
                ["ExpectedThreshold"] = disruptionRecord.ExpectedThreshold,
                ["RiskLevel"] = disruptionRecord.RiskLevel,
                ["Message"] = disruptionRecord.Message,
                ["Timestamp"] = disruptionRecord.Timestamp
            };

            await table.PutItemAsync(document);

            if (riskLevel == "HIGH" || riskLevel == "MEDIUM")
            {
                await _sns.PublishAsync(new PublishRequest
                {
                    TopicArn = snsTopicArn,
                    Subject = $"Production Disruption Alert - {riskLevel}",
                    Message = JsonSerializer.Serialize(disruptionRecord)
                });
            }

            context.Logger.LogLine($"Processed event with risk level: {riskLevel}");
        }
    }
}

public class ProductionEvent
{
    public string PlantId { get; set; } = string.Empty;
    public string MaterialId { get; set; } = string.Empty;
    public string EventType { get; set; } = string.Empty;
    public double QuantityUsed { get; set; }
    public double ExpectedThreshold { get; set; }
    public string Timestamp { get; set; } = string.Empty;
}

public class DisruptionRecord
{
    public string DisruptionId { get; set; } = string.Empty;
    public string PlantId { get; set; } = string.Empty;
    public string MaterialId { get; set; } = string.Empty;
    public string EventType { get; set; } = string.Empty;
    public double QuantityUsed { get; set; }
    public double ExpectedThreshold { get; set; }
    public string RiskLevel { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public string Timestamp { get; set; } = string.Empty;
}
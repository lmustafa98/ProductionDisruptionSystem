using System.Text.Json;
using Amazon.Lambda.APIGatewayEvents;
using Amazon.Lambda.Core;
using Amazon.SQS;
using Amazon.SQS.Model;

[assembly: LambdaSerializer(typeof(Amazon.Lambda.Serialization.SystemTextJson.DefaultLambdaJsonSerializer))]

namespace IngestProductionEventFunction;

public class Function
{
    private readonly IAmazonSQS _sqs;

    public Function()
    {
        _sqs = new AmazonSQSClient();
    }

    public async Task<APIGatewayProxyResponse> FunctionHandler(APIGatewayProxyRequest request, ILambdaContext context)
    {
        try
        {
            var productionEvent = JsonSerializer.Deserialize<ProductionEvent>(request.Body ?? "{}");

            if (productionEvent == null ||
                string.IsNullOrWhiteSpace(productionEvent.PlantId) ||
                string.IsNullOrWhiteSpace(productionEvent.MaterialId) ||
                string.IsNullOrWhiteSpace(productionEvent.EventType) ||
                string.IsNullOrWhiteSpace(productionEvent.Timestamp))
            {
                return new APIGatewayProxyResponse
                {
                    StatusCode = 400,
                    Body = JsonSerializer.Serialize(new { message = "Invalid or missing required fields" })
                };
            }

            var queueUrl = Environment.GetEnvironmentVariable("QUEUE_URL");

            await _sqs.SendMessageAsync(new SendMessageRequest
            {
                QueueUrl = queueUrl,
                MessageBody = JsonSerializer.Serialize(productionEvent)
            });

            return new APIGatewayProxyResponse
            {
                StatusCode = 200,
                Body = JsonSerializer.Serialize(new
                {
                    message = "Production event received successfully",
                    data = productionEvent
                })
            };
        }
        catch (Exception ex)
        {
            context.Logger.LogLine(ex.ToString());

            return new APIGatewayProxyResponse
            {
                StatusCode = 500,
                Body = JsonSerializer.Serialize(new { message = "Internal server error", error = ex.Message })
            };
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
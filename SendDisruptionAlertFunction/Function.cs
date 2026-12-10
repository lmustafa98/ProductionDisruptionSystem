using Amazon.Lambda.Core;
using Amazon.Lambda.SNSEvents;

[assembly: LambdaSerializer(typeof(Amazon.Lambda.Serialization.SystemTextJson.DefaultLambdaJsonSerializer))]

namespace SendDisruptionAlertFunction;

public class Function
{
    public Task FunctionHandler(SNSEvent snsEvent, ILambdaContext context)
    {
        foreach (var record in snsEvent.Records)
        {
            context.Logger.LogLine("Alert received");
            context.Logger.LogLine($"Subject: {record.Sns.Subject}");
            context.Logger.LogLine($"Message: {record.Sns.Message}");
        }

        return Task.CompletedTask;
    }
}
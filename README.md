# Production Disruption System

A .NET 8 serverless demo that detects unusually high material usage. API Gateway accepts production events and the ingest Lambda queues them in SQS. The analysis Lambda stores the result in DynamoDB and publishes medium and high alerts to SNS. The alert Lambda writes alert details to CloudWatch Logs.

## Build

Install the .NET 8 SDK and run from the solution directory.

```powershell
dotnet build ProductionDisruptionSystem.sln
```

The [SAM template](template.yaml) describes the AWS resources. With the AWS SAM CLI installed, run `sam validate --lint` to check the template and `sam build` to package the functions. The full pipeline requires AWS services. This repository has no automatic AWS deployment workflow. Before making the sample API reachable, configure authentication for the event endpoint and use a sandbox AWS account with synthetic data.

## Example production event

Send this JSON to `POST /events` on a configured test stack.

```json
{
  "PlantId": "demo-plant",
  "MaterialId": "demo-material",
  "EventType": "MaterialConsumption",
  "QuantityUsed": 110,
  "ExpectedThreshold": 100,
  "Timestamp": "2026-01-15T12:00:00Z"
}
```

The ingest response confirms the event was queued. The analysis should save a `HIGH` result and the alert Lambda should log the SNS notification. A quantity at or above 80% of the threshold is `MEDIUM`, and a quantity below that is `LOW`. A quantity above the threshold is `HIGH`.

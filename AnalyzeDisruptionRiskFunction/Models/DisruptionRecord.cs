using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AnalyzeDisruptionRiskFunction.Models
{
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
}

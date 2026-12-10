using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AnalyzeDisruptionRiskFunction.Models
{
    public class ProductionEvent
    {
        public string PlantId { get; set; } = string.Empty;
        public string MaterialId { get; set; } = string.Empty;
        public string EventType { get; set; } = string.Empty;
        public double QuantityUsed { get; set; }
        public double ExpectedThreshold { get; set; }
        public string Timestamp { get; set; } = string.Empty;
    }
}

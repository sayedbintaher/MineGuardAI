using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MineGuardAI.Domain.Common;
using MineGuardAI.Domain.Enums;

namespace MineGuardAI.Domain.Entities
{
    public class AIRecommendation : BaseEntity
    {
        public Guid InspectionId { get; set; }
        public RiskLevel RiskLevel { get; set; }
        public string Summary { get; set; } = string.Empty;
        public string[] PossibleCauses { get; set; } = Array.Empty<string>();
        public string[] RecommendedActions { get; set; } = Array.Empty<string>();
        public WorkOrderPriority SuggestedPriority { get; set; } 
        public string ModelName { get; set; } = string.Empty;
        public DateTime GeneratedAt { get; set; } = DateTime.UtcNow;
        public Guid GeneratedBy { get; set; }
        public Inspection Inspection { get; set; } = null!;
        public WorkOrder? WorkOrder { get; set; }
    }
}
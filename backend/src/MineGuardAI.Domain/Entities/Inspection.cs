using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MineGuardAI.Domain.Common;
using MineGuardAI.Domain.Enums;

namespace MineGuardAI.Domain.Entities
{
    public class Inspection : AuditableEntity
    {
        public Guid EquipmentId { get; set; }
        public Guid TechnicianId { get; set; }
        public DateTime InspectionDate { get; set; }
        public decimal OperatingHours { get; set; }
        public decimal? Temperature { get; set; }
        public decimal? VibrationLevel { get; set; }
        public InspectionCondition Condition { get; set; }
        public string Findings { get; set; } = string.Empty;
        public Equipment Equipment { get; set; } = null!;
        public Technician Technician { get; set; } = null!;
        public AIRecommendation? AIRecommendation { get; set; }
    }
}
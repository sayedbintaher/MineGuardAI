using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MineGuardAI.Domain.Common;
using MineGuardAI.Domain.Enums;

namespace MineGuardAI.Domain.Entities
{
    public class WorkOrder : AuditableEntity
    {
        public Guid EquipmentId { get; set; }
        public Guid? TechnicianId { get; set; }
        public Guid? MaintenanceScheduleId { get; set; }
        public Guid? AIRecommendationId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public WorkOrderType Type { get; set; }
        public WorkOrderPriority Priority { get; set; } = WorkOrderPriority.Medium;
        public WorkOrderStatus Status { get; set; } = WorkOrderStatus.Pending;
        public decimal? EstimatedCost { get; set; }
        public decimal? ActualCost { get; set; }
        public DateOnly? ScheduledDate { get; set; }
        public DateTime? StartedAt { get; set; }
        public DateTime? CompletedAt { get; set; }
        public Equipment Equipment { get; set; } = null!;
        public Technician? Technician { get; set; }
        public MaintenanceSchedule? MaintenanceSchedule { get; set; }
        public AIRecommendation? AIRecommendation { get; set; }
        public ICollection<WorkOrderActivity> Activities { get; set; } = new List<WorkOrderActivity>();
    }
}
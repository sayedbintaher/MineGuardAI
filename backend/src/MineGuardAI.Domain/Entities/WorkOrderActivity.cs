using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MineGuardAI.Domain.Common;
using MineGuardAI.Domain.Enums;

namespace MineGuardAI.Domain.Entities
{
    public class WorkOrderActivity : BaseEntity
    {
        public Guid WorkOrderId { get; set; }
        public WorkOrderStatus? PreviousStatus { get; set; }
        public WorkOrderStatus NewStatus { get; set; }
        public string? Remarks { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public Guid CreatedBy { get; set; }
        public WorkOrder WorkOrder { get; set; } = null!;
    }
}
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MineGuardAI.Domain.Common;

namespace MineGuardAI.Domain.Entities
{
    public class MaintenanceSchedule : AuditableEntity
    {
        public Guid EquipmentId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public int IntervalDays { get; set; }
        public DateOnly? LastMaintenanceDate { get; set; }
        public DateOnly NextMaintenanceDate { get; set; }
        public bool IsActive { get; set; } = true;
        public Equipment Equipment { get; set; } = null!;
        public ICollection<WorkOrder> WorkOrders { get; set; } = new List<WorkOrder>();
    }
}
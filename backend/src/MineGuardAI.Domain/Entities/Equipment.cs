using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MineGuardAI.Domain.Common;
using MineGuardAI.Domain.Enums;

namespace MineGuardAI.Domain.Entities
{
    public class Equipment : AuditableEntity
    {
        public Guid CategoryId { get; set; }
        public string AssetCode { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string SerialNumber { get; set; } = string.Empty;
        public string Manufacturer { get; set; } = string.Empty;
        public string Model { get; set; } = string.Empty;
        public EquipmentStatus Status { get; set; } = EquipmentStatus.Operational;
        public DateOnly? PurchaseDate { get; set; }
        public decimal? PurchaseCost { get; set; }
        public decimal OperatingHours { get; set; }
        public EquipmentCategory Category { get; set; } = null!;
        public EquipmentSpecification? Specification { get; set; }
        public ICollection<WorkOrder> WorkOrders { get; set; } = new List<WorkOrder>();
        public ICollection<Inspection> Inspections { get; set; } = new List<Inspection>();
        public ICollection<MaintenanceSchedule> MaintenanceSchedules { get; set; } = new List<MaintenanceSchedule>();

    }
}
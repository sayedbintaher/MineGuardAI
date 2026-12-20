using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MineGuardAI.Domain.Common;

namespace MineGuardAI.Domain.Entities
{
    public class Technician : AuditableEntity
    {
        public Guid UserId { get; set; }
        public string EmployeeCode { get; set; } = string.Empty;
        public string Specialization { get; set; } = string.Empty;
        public string? PhoneNumber { get; set; }
        public bool IsActive { get; set; }
        public User User { get; set; } = null!;
        public ICollection<WorkOrder> WorkOrders { get; set; } = new List<WorkOrder>();
        public ICollection<Inspection> Inspections { get; set; } = new List<Inspection>();
    }
}
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MineGuardAI.Domain.Common;

namespace MineGuardAI.Domain.Entities
{
    public class EquipmentCategory : AuditableEntity
    {
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public bool IsActive { get; set; } = true;
        public ICollection<Equipment> Equipment { get; set; } = new List<Equipment>();
    }
}
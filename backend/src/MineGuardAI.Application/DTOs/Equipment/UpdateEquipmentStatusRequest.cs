using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MineGuardAI.Domain.Enums;

namespace MineGuardAI.Application.DTOs.Equipment
{
    public class UpdateEquipmentStatusRequest
    {
        public EquipmentStatus? Status { get; set; }
    }
}
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MineGuardAI.Application.Common;
using MineGuardAI.Domain.Enums;

namespace MineGuardAI.Application.DTOs.Equipment
{
    public class EquipmentFilterRequest : PaginationRequest
    {
        public string? Search { get; set; }
        public Guid? CategoryId { get; set; }
        public EquipmentStatus? Status { get; set; }
        public string SortBy { get; set; } = "createdAt";
        public string SortDirection { get; set; } = "desc";
    }
}
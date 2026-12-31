using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MineGuardAI.Domain.Enums;

namespace MineGuardAI.Application.DTOs.Equipment
{
    public class EquipmentSpecificationResponse
    {
        public Guid Id { get; set; }
        public Guid EquipmentId { get; set; }
        public string? EngineType { get; set; }
        public decimal? PowerRating { get; set; }
        public FuelType? FuelType { get; set; }
        public decimal? Weight { get; set; }
        public decimal? MaxOperatingTemperature { get; set; }
        public string? AdditionalNotes { get; set; }
    }
}
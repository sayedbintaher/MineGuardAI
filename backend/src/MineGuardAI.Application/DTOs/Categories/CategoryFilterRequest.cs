using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MineGuardAI.Application.DTOs.Categories
{
    public class CategoryFilterRequest
    {
        public string? Search { get; set; }
        public bool? IsActive { get; set; }
    }
}
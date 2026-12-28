using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MineGuardAI.Application.DTOs.Categories
{
    public class CreateCategoryRequest
    {
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; } 
    }
}
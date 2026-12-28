using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MineGuardAI.Application.DTOs.Users
{
    public class UpdateUserStatusRequest
    {
        public bool? IsActive { get; set; }
    }
}
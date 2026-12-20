using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MineGuardAI.Domain.Enums
{
    public enum WorkOrderStatus
    {
        Pending = 1,
        Assigned = 2, 
        InProgress = 3,
        Completed = 4,
        Cancelled = 5
    } 
}
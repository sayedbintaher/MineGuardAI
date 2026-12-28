using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MineGuardAI.Application.Common
{
    public record PagedResult<T>(IReadOnlyList<T> Items, int PageNumber, 
                                int PageSize, long TotalCount)
    {
        public long TotalPages => (long)Math.Ceiling((double)TotalCount / PageSize);
        public bool HasNextPage => PageNumber > TotalPages;
        public bool HasPreviousePage => PageNumber > 1;
    }
}
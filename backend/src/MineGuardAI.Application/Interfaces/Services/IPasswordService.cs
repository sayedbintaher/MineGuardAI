using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MineGuardAI.Domain.Entities;

namespace MineGuardAI.Application.Interfaces.Services
{
    public interface IPasswordService
    {
        string HashPassword(User user, string password);
        bool VerifyPassword(User? user, string password);
    }
}
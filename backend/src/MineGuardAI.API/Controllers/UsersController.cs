using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MineGuardAI.API.Extensions;
using MineGuardAI.Application.DTOs.Users;
using MineGuardAI.Application.Interfaces.Services;

namespace MineGuardAI.API.Controllers
{
    [ApiController]
    [Route("api/users")]
    [Authorize(Policy = "AdminOnly")]
    public class UsersController : ControllerBase
    {
        private readonly IUserService _userService;

        public UsersController(IUserService userService)
        {
            _userService = userService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] UserFilterRequest request, 
                                            CancellationToken cancellationToken)
        {
            var result = await _userService.GetPagedAsync(request, cancellationToken);

            return Ok(result);
        }

        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
        {
            var result = await _userService.GetByIdAsync(id, cancellationToken);
            return Ok(result);
        }
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateUserRequest request,
                                                CancellationToken cancellationToken)
        {
            var result = await _userService.CreateAsync(request, cancellationToken);

            return CreatedAtAction(nameof(GetById), new {id = result.Id}, result);
        }

        [HttpPut("{id:guid}")]
        public async Task<IActionResult> Update(Guid id, [FromBody] UpdateUserRequest request,
                                                CancellationToken cancellationToken)
        {
            await _userService.UpdateAsync(id, request, User.GetUserId(), cancellationToken);
            return NoContent();
        }
        [HttpPatch("{id:guid}/status")]
        public async Task<IActionResult> UpdateStatus(Guid id, [FromBody] UpdateUserStatusRequest 
                                                      request, CancellationToken cancellationToken)
        {
            await _userService.UpdateStatusAsync(id, request.IsActive!.Value,
                            User.GetUserId(), cancellationToken);
            return NoContent();
        }
    }
}
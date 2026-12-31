using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MineGuardAI.API.Extensions;
using MineGuardAI.Application.DTOs.Equipment;
using MineGuardAI.Application.Interfaces.Services;

namespace MineGuardAI.API.Controllers;

[ApiController]
[Route("api/equipment")]
[Authorize]
public class EquipmentController : ControllerBase
{
    private readonly IEquipmentService _equipmentService;

    public EquipmentController(
        IEquipmentService equipmentService)
    {
        _equipmentService = equipmentService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll(
        [FromQuery] EquipmentFilterRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _equipmentService.GetPagedAsync(
            request,
            cancellationToken);

        return Ok(result);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(
        Guid id,
        CancellationToken cancellationToken)
    {
        var result = await _equipmentService.GetByIdAsync(
            id,
            cancellationToken);

        return Ok(result);
    }

    [HttpPost]
    [Authorize(Policy = "SupervisorOrAdmin")]
    public async Task<IActionResult> Create(
        [FromBody] CreateEquipmentRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _equipmentService.CreateAsync(
            request,
            User.GetUserId(),
            cancellationToken);

        return CreatedAtAction(
            nameof(GetById),
            new { id = result.Id },
            result);
    }

    [HttpPut("{id:guid}")]
    [Authorize(Policy = "SupervisorOrAdmin")]
    public async Task<IActionResult> Update(
        Guid id,
        [FromBody] UpdateEquipmentRequest request,
        CancellationToken cancellationToken)
    {
        await _equipmentService.UpdateAsync(
            id,
            request,
            User.GetUserId(),
            cancellationToken);

        return NoContent();
    }

    [HttpPatch("{id:guid}/status")]
    [Authorize(Policy = "SupervisorOrAdmin")]
    public async Task<IActionResult> UpdateStatus(
        Guid id,
        [FromBody] UpdateEquipmentStatusRequest request,
        CancellationToken cancellationToken)
    {
        await _equipmentService.UpdateStatusAsync(
            id,
            request,
            User.GetUserId(),
            cancellationToken);

        return NoContent();
    }

    [HttpGet("{id:guid}/specifications")]
    public async Task<IActionResult> GetSpecifications(
        Guid id,
        CancellationToken cancellationToken)
    {
        var result =
            await _equipmentService.GetSpecificationAsync(
                id,
                cancellationToken);

        return Ok(result);
    }

    [HttpPut("{id:guid}/specifications")]
    [Authorize(Policy = "SupervisorOrAdmin")]
    public async Task<IActionResult> UpsertSpecifications(
        Guid id,
        [FromBody]
        UpsertEquipmentSpecificationRequest request,
        CancellationToken cancellationToken)
    {
        await _equipmentService.UpsertSpecificationAsync(
            id,
            request,
            User.GetUserId(),
            cancellationToken);

        return NoContent();
    }
}
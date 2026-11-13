using Backend.DTOs;
using Backend.Services;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;

namespace Backend.Controllers;

[Route("api/[controller]")]
[ApiController]
public class InventoryController : ControllerBase
{
    private readonly IValidator<InventoryInsertDto> _inventoryInsertValidator;
    private readonly IValidator<InventoryUpdateDto> _inventoryUpdateValidator;
    private readonly ICommonService<InventoryDto, InventoryInsertDto, InventoryUpdateDto> _inventoryService;

    public InventoryController(
        IValidator<InventoryInsertDto> inventoryInsertValidator,
        IValidator<InventoryUpdateDto> inventoryUpdateValidator,
        [FromKeyedServices("inventoryService")]
        ICommonService<InventoryDto, InventoryInsertDto, InventoryUpdateDto> inventoryService)
    {
        _inventoryInsertValidator = inventoryInsertValidator;
        _inventoryUpdateValidator = inventoryUpdateValidator;
        _inventoryService = inventoryService;
    }

    [HttpGet]
    public async Task<IEnumerable<InventoryDto>> Get() =>
        await _inventoryService.Get();

    [HttpGet("{id}")]
    public async Task<ActionResult<InventoryDto>> GetById(int id)
    {
        var inventory = await _inventoryService.GetById(id);
        return inventory == null ? NotFound() : Ok(inventory);
    }

    [HttpPost]
    public async Task<ActionResult<InventoryDto>> Add(InventoryInsertDto inventoryInsertDto)
    {
        var validationResult = await _inventoryInsertValidator.ValidateAsync(inventoryInsertDto);
        if (!validationResult.IsValid)
        {
            return BadRequest(validationResult.Errors);
        }

        var inventoryDto = await _inventoryService.Add(inventoryInsertDto);
        return CreatedAtAction(nameof(GetById), new { id = inventoryDto.InventoryId }, inventoryDto);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<InventoryDto>> Update(int id, InventoryUpdateDto inventoryUpdateDto)
    {
        var validationResult = await _inventoryUpdateValidator.ValidateAsync(inventoryUpdateDto);
        if (!validationResult.IsValid)
        {
            return BadRequest(validationResult.Errors);
        }

        var inventory = await _inventoryService.Update(id, inventoryUpdateDto);
        return inventory == null ? NotFound() : Ok(inventory);
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult<InventoryDto>> Delete(int id)
    {
        var inventory = await _inventoryService.Delete(id);
        return inventory == null ? NotFound() : Ok(inventory);
    }
}

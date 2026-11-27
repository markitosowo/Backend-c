using System;
using Backend.DTOs;
using Backend.Services;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;

namespace Backend.Controllers;

[Route("api/[controller]")]
[ApiController]
public class SaleController : ControllerBase
{
    private readonly IValidator<SaleInsertDto> _saleInsertValidator;
    private readonly IValidator<SaleUpdateDto> _saleUpdateValidator;
    private readonly ICommonService<SaleDto, SaleInsertDto, SaleUpdateDto> _saleService;

    public SaleController(
        IValidator<SaleInsertDto> saleInsertValidator,
        IValidator<SaleUpdateDto> saleUpdateValidator,
        [FromKeyedServices("saleService")]
        ICommonService<SaleDto, SaleInsertDto, SaleUpdateDto> saleService)
    {
        _saleInsertValidator = saleInsertValidator;
        _saleUpdateValidator = saleUpdateValidator;
        _saleService = saleService;
    }

    [HttpGet]
    public async Task<IEnumerable<SaleDto>> Get() =>
        await _saleService.Get();

    [HttpGet("{id}")]
    public async Task<ActionResult<SaleDto>> GetById(int id)
    {
        var sale = await _saleService.GetById(id);
        return sale == null ? NotFound() : Ok(sale);
    }

    [HttpPost]
    public async Task<ActionResult<SaleDto>> Add(SaleInsertDto saleInsertDto)
    {
        var validationResult = await _saleInsertValidator.ValidateAsync(saleInsertDto);
        if (!validationResult.IsValid)
        {
            return BadRequest(validationResult.Errors);
        }

        var saleDto = await _saleService.Add(saleInsertDto);
        return CreatedAtAction(nameof(GetById), new { id = saleDto.SaleId }, saleDto);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<SaleDto>> Update(int id, SaleUpdateDto saleUpdateDto)
    {
        var validationResult = await _saleUpdateValidator.ValidateAsync(saleUpdateDto);
        if (!validationResult.IsValid)
        {
            return BadRequest(validationResult.Errors);
        }

        var sale = await _saleService.Update(id, saleUpdateDto);
        return sale == null ? NotFound() : Ok(sale);
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult<SaleDto>> Delete(int id)
    {
        var sale = await _saleService.Delete(id);
        return sale == null ? NotFound() : Ok(sale);
    }
}

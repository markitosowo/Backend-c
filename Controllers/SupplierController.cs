using System;
using Backend.DTOs;
using Backend.Models;
using Backend.Services;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;

namespace Backend.Controllers;


[Route("api/[controller]")]
[ApiController]
public class SupplierController : ControllerBase
{
    private IValidator<SupplierInsertDto> _supplierInsertValidator;
    private IValidator<SupplierUpdateDto> _supplierUpdateValidator;
    private ICommonService<SupplierDto, SupplierInsertDto, SupplierUpdateDto> _supplierService;


    //-------------------------------------------------------

        public SupplierController(
            IValidator<SupplierInsertDto> supplierInsertValidator,
            IValidator<SupplierUpdateDto> supplierUpdateValidator,
            [FromKeyedServices("supplierService")] ICommonService<SupplierDto, SupplierInsertDto, SupplierUpdateDto> supplierService)
        {
            _supplierInsertValidator = supplierInsertValidator;
            _supplierUpdateValidator = supplierUpdateValidator;
            _supplierService         = supplierService;
        }
        [HttpGet]
        public async Task<IEnumerable<SupplierDto>> Get() =>
        await _supplierService.Get();

        [HttpGet("{id}")]
        public async Task<ActionResult<SupplierDto>> GetById(int id)
        {
            var supplier = await _supplierService.GetById(id);
            return supplier == null ? NotFound() : Ok(supplier);
        }

        [HttpPost]
        public async Task<ActionResult<SupplierDto>> Add(SupplierInsertDto supplierInsertDto)
        {
            var validationResult = await _supplierInsertValidator.ValidateAsync(supplierInsertDto);

            if (!validationResult.IsValid)
            {
                return BadRequest(validationResult.Errors);
            }
            var supplierDto = await _supplierService.Add(supplierInsertDto);

            return CreatedAtAction(nameof(GetById), new { id = supplierDto.SupplierId }, supplierDto);
        }


        [HttpPut("{id}")]
        public async Task<ActionResult<SupplierDto>> Update(int id, SupplierUpdateDto supplierUpdateDto)
        {
            var validationResult = await _supplierUpdateValidator.ValidateAsync(supplierUpdateDto);

            if (!validationResult.IsValid)
            {
                return BadRequest(validationResult.Errors);
            }
            var supplier = await _supplierService.Update(id, supplierUpdateDto);
            return supplier == null ? NotFound() : Ok(supplier);
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult<SupplierDto>> Delete(int id)
        {
            var supplier = await _supplierService.Delete(id);
            if (supplier == null)
            {
                return NotFound();
            }
            return Ok(supplier);
        }

    }




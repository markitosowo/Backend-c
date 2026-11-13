using System;
using Backend.DTOs;
using Backend.Models;
using Backend.Repository;

namespace Backend.Services;

public class SupplierService : ICommonService<SupplierDto, SupplierInsertDto, SupplierUpdateDto>
{

    private IRepository<Supplier> _supplierRepository;

    public SupplierService(IRepository<Supplier> supplierRepository)
    {
        _supplierRepository = supplierRepository;
    }

    //--------------------------------------------------

    public async Task<IEnumerable<SupplierDto>> Get()

    {
        var suppliers = await _supplierRepository.Get();
        return suppliers.Select(
                b => new SupplierDto
                {
                    SupplierId = b.SupplierId,
                    Name = b.Name,
                    Country = b.Country,
                    Phone = b.Phone,
                    BrandId = b.BrandId

                }
         );
    }

    public async Task<SupplierDto> GetById(int id)
    {
        var supplier = await _supplierRepository.GetById(id);
        if (supplier != null)
        {
            var supplierDto = new SupplierDto
            {
                SupplierId = supplier.SupplierId,
                Name = supplier.Name,
                Country = supplier.Country,
                Phone = supplier.Phone,
                BrandId = supplier.BrandId,


            };
            return supplierDto;
        }
        return null;
    }

    public async Task<SupplierDto> Add(SupplierInsertDto supplierInsertDto)
    {
        var supplier = new Supplier()
        {
            Name = supplierInsertDto.Name,
            Country = supplierInsertDto.Country,
            Phone = supplierInsertDto.Phone,
            BrandId = supplierInsertDto.BrandId
        };
        await _supplierRepository.Add(supplier);
        await _supplierRepository.save();
        var supplierDto = new SupplierDto()
        {
            SupplierId = supplier.SupplierId,
            Name = supplier.Name,
            Country = supplier.Country,
            Phone = supplier.Phone,
            BrandId = supplier.BrandId

        };
        return supplierDto;
    }

    public async Task<SupplierDto> Update(int id, SupplierUpdateDto supplierUpdateDto)
    {
        var supplier = await _supplierRepository.GetById(id);
        if (supplier != null)
        {
            supplier.Name = supplierUpdateDto.Name;
            supplier.Country = supplierUpdateDto.Country;
            supplier.Phone = supplierUpdateDto.Phone;
            supplier.BrandId = supplierUpdateDto.BrandId;
            _supplierRepository.Update(supplier);
            _supplierRepository.save();

            await _supplierRepository.save();
            var supplierDto = new SupplierDto()
            {
                SupplierId = supplier.SupplierId,
                Name = supplier.Name,
                Country = supplier.Country,
                Phone = supplier.Phone,
                BrandId = supplier.BrandId

            };
            return supplierDto;
        }

        return null;
    }
    public async Task<SupplierDto> Delete(int id)
    {
        var supplier = await _supplierRepository.GetById(id);
        if (supplier != null)
        {
            _supplierRepository.Delete(supplier);
            await _supplierRepository.save();
            var supplierDto = new SupplierDto
            {
                SupplierId = supplier.SupplierId,
                Name = supplier.Name,
                Country = supplier.Country,
                Phone = supplier.Phone,
                BrandId = supplier.BrandId
            };
            return supplierDto;
        }

        return null;
    }





}

using System;
using Backend.DTOs;
using Backend.Models;
using Backend.Repository;

namespace Backend.Services;

public class SaleService: ICommonService<SaleDto, SaleInsertDto, SaleUpdateDto>
{

    private IRepository<Sale> _saleRepository;

    public SaleService(IRepository<Supplier> salerRepository)
    {
        _saleRepository = salerRepository;
    }

    //--------------------------------------------------

    public async Task<IEnumerable<SupplierDto>> Get()

    {
        var sales = await salerRepository.Get();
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

    Task<IEnumerable<SaleDto>> ICommonService<SaleDto, SaleInsertDto, SaleUpdateDto>.Get()
    {
        throw new NotImplementedException();
    }

    Task<SaleDto> ICommonService<SaleDto, SaleInsertDto, SaleUpdateDto>.GetById(int id)
    {
        throw new NotImplementedException();
    }

    public Task<SaleDto> Add(SaleInsertDto beerInsert)
    {
        throw new NotImplementedException();
    }

    public Task<SaleDto> Update(int id, SaleUpdateDto beerUpdateDto)
    {
        throw new NotImplementedException();
    }

    Task<SaleDto> ICommonService<SaleDto, SaleInsertDto, SaleUpdateDto>.Delete(int id)
    {
        throw new NotImplementedException();
    }
}
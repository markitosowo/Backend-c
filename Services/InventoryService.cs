using Backend.DTOs;
using Backend.Models;
using Backend.Repository;

namespace Backend.Services;

public class InventoryService : ICommonService<InventoryDto, InventoryInsertDto, InventoryUpdateDto>
{
    private readonly IRepository<Inventory> _inventoryRepository;

    public InventoryService(IRepository<Inventory> inventoryRepository)
    {
        _inventoryRepository = inventoryRepository;
    }

    public async Task<IEnumerable<InventoryDto>> Get()
    {
        var inventories = await _inventoryRepository.Get();
        return inventories.Select(ToDto);
    }

    public async Task<InventoryDto> GetById(int id)
    {
        var inventory = await _inventoryRepository.GetById(id);
        return inventory == null ? null : ToDto(inventory);
    }

    public async Task<InventoryDto> Add(InventoryInsertDto inventoryInsertDto)
    {
        var inventory = new Inventory
        {
            BeerId = inventoryInsertDto.BeerId,
            Quantity = inventoryInsertDto.Quantity,
            BatchNum = inventoryInsertDto.BatchNum,
            ProductionDate = inventoryInsertDto.ProductionDate,
            StorageSection = inventoryInsertDto.StorageSection,
            PurchasePrice = inventoryInsertDto.PurchasePrice,
            BestBeforeDate = inventoryInsertDto.BestBeforeDate
        };

        await _inventoryRepository.Add(inventory);
        await _inventoryRepository.save();
        return ToDto(inventory);
    }

    public async Task<InventoryDto> Update(int id, InventoryUpdateDto inventoryUpdateDto)
    {
        var inventory = await _inventoryRepository.GetById(id);
        if (inventory == null)
        {
            return null;
        }

        inventory.BeerId = inventoryUpdateDto.BeerId;
        inventory.Quantity = inventoryUpdateDto.Quantity;
        inventory.BatchNum = inventoryUpdateDto.BatchNum;
        inventory.ProductionDate = inventoryUpdateDto.ProductionDate;
        inventory.StorageSection = inventoryUpdateDto.StorageSection;
        inventory.PurchasePrice = inventoryUpdateDto.PurchasePrice;
        inventory.BestBeforeDate = inventoryUpdateDto.BestBeforeDate;

        _inventoryRepository.Update(inventory);
        await _inventoryRepository.save();
        return ToDto(inventory);
    }

    public async Task<InventoryDto> Delete(int id)
    {
        var inventory = await _inventoryRepository.GetById(id);
        if (inventory == null)
        {
            return null;
        }

        _inventoryRepository.Delete(inventory);
        await _inventoryRepository.save();
        return ToDto(inventory);
    }

    private static InventoryDto ToDto(Inventory inventory) => new()
    {
        InventoryId = inventory.InventoryId,
        BeerId = inventory.BeerId,
        Quantity = inventory.Quantity,
        BatchNum = inventory.BatchNum,
        ProductionDate = inventory.ProductionDate,
        StorageSection = inventory.StorageSection,
        PurchasePrice = inventory.PurchasePrice,
        BestBeforeDate = inventory.BestBeforeDate
    };
}
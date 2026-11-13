using System;

namespace Backend.DTOs;

public class InventoryDto
{

    public int InventoryId { get; set; }

    public int BeerId { get; set; }

    public int Quantity { get; set; }

    public int BatchNum { get; set; }                           //Numero de lote

    public DateTime ProductionDate { get; set; }

    public string StorageSection { get; set; }   //seccion de almacen

    public decimal PurchasePrice { get; set; }                   //Precio de compra

    public DateTime BestBeforeDate { get; set; }                 //Fecha de consumo
}

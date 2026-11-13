using System;

namespace Backend.DTOs;

public class SupplierInsertDto
{


    public int SupplierId { get; set; }
    
    public int BrandId { get; set; }

    public string Name { get; set; }

    public string Country { get; set; }

    public int Phone { get; set; }


}

using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Backend.Models;

public class Supplier
{

    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int SupplierId { get; set; }
    public int BrandId { get; set; }

    public string Name { get; set; }

    public string Country { get; set; }

    public int Phone { get; set; }


    [ForeignKey("BrandId")]
    public virtual Brand Brand { get; set; }
}


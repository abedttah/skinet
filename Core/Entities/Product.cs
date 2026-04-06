using System;

namespace Core.Entities;

public class Product : BaseEntity
{

public required String name { get; set; }   
public required String description { get; set; }
public decimal price { get; set; }
public  required String pictureUrl { get; set; }
public required String Brand { get; set; }      
public required String Type{ get; set; }
public int quantityInStock { get; set; }


}

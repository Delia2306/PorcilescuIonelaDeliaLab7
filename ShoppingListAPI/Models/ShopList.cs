using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace ShoppingListAPI.Models;

public class ShopList
{
    public int ID { get; set; }

    [Required, StringLength(250)]
    public string Description { get; set; } = string.Empty;

    public DateTime Date { get; set; }

    [Precision(18, 2)]
    public decimal Budget { get; set; }
}
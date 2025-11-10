using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace MyMvcApp.Models;

[Table("orders")]
public partial class Order
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Column("order_date", TypeName = "timestamp without time zone")]
    public DateTime? OrderDate { get; set; }

    [Column("user_id")]
    public int? UserId { get; set; }

    [InverseProperty("Order")]
    public virtual ICollection<OrdersProduct> OrdersProducts { get; set; } = new List<OrdersProduct>();

    [ForeignKey("UserId")]
    [InverseProperty("Orders")]
    public virtual User? User { get; set; }

    [Column("address_id")]
    public int? AddressId { get; set; }
    [ForeignKey(nameof(AddressId))]
    public virtual Address? Address { get; set; }
}

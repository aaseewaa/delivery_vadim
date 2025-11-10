using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace MyMvcApp.Models;

[Table("addresses")]
public partial class Address
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Column("street")]
    [StringLength(50)]
    public string? Street { get; set; }

    [Column("house")]
    [StringLength(50)]
    public string? House { get; set; }

    [Column("apart")]
    [StringLength(50)]
    public string? Apart { get; set; }

    [Column("user_id")]
    public int? UserId { get; set; }

    [ForeignKey("UserId")]
    [InverseProperty("Addresses")]
    public virtual User? User { get; set; }
}

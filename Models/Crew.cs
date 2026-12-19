using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ASA_Management.Models;

[Table("Crew")]
public partial class Crew
{
    [Key]
    [Column("ID")]
    public int Id { get; set; }

    [ForeignKey("Id")]
    [InverseProperty("Crew")]
    public virtual Artist IdNavigation { get; set; } = null!;

    [ForeignKey("Crew")]
    [InverseProperty("Crews")]
    public virtual ICollection<Artist> Artists { get; set; } = new List<Artist>();
}

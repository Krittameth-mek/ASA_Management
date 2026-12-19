using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ASA_Management.Models;

[Table("Song")]
public partial class Song
{
    [Key]
    [Column("ID")]
    public int Id { get; set; }

    [Unicode(false)]
    public string Name { get; set; } = null!;

    public int Performer { get; set; }

    [Column(TypeName = "text")]
    public string? Lyrics { get; set; }

    public bool IsDelete { get; set; }

    [ForeignKey("Performer")]
    [InverseProperty("Songs")]
    public virtual Artist PerformerNavigation { get; set; } = null!;

    [ForeignKey("Song")]
    [InverseProperty("Songs")]
    public virtual ICollection<Album> Albums { get; set; } = new List<Album>();
}

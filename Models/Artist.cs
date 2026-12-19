using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ASA_Management.Models;

[Table("Artist")]
public partial class Artist
{
    [Key]
    [Column("ID")]
    public int Id { get; set; }

    [Unicode(false)]
    public string Name { get; set; } = null!;

    public bool IsDelete { get; set; }

    [InverseProperty("IdNavigation")]
    public virtual Crew? Crew { get; set; }

    [InverseProperty("PerformerNavigation")]
    public virtual ICollection<Song> Songs { get; set; } = new List<Song>();

    [ForeignKey("Member")]
    [InverseProperty("Members")]
    public virtual ICollection<Artist> Bands { get; set; } = new List<Artist>();

    [ForeignKey("Artist")]
    [InverseProperty("Artists")]
    public virtual ICollection<Crew> Crews { get; set; } = new List<Crew>();

    [ForeignKey("Band")]
    [InverseProperty("Bands")]
    public virtual ICollection<Artist> Members { get; set; } = new List<Artist>();
}

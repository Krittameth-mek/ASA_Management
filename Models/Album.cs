using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ASA_Management.Models;

[Table("Album")]
public partial class Album
{
    [Key]
    [Column("ID")]
    public int Id { get; set; }

    [Unicode(false)]
    public string Name { get; set; } = null!;

    [Column(TypeName = "text")]
    public string? Description { get; set; }

    public bool IsDelete { get; set; }

    [InverseProperty("IdNavigation")]
    public virtual AlbumCover? AlbumCover { get; set; }

    [ForeignKey("Album")]
    [InverseProperty("Albums")]
    public virtual ICollection<Song> Songs { get; set; } = new List<Song>();
}

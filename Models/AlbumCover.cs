using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ASA_Management.Models;

[Table("AlbumCover")]
public partial class AlbumCover
{
    [Key]
    [Column("ID")]
    public int Id { get; set; }

    [Column("FileID")]
    public int? FileId { get; set; }

    [ForeignKey("FileId")]
    [InverseProperty("AlbumCovers")]
    public virtual FileInformation? File { get; set; }

    [ForeignKey("Id")]
    [InverseProperty("AlbumCover")]
    public virtual Album IdNavigation { get; set; } = null!;
}

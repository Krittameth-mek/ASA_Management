using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ASA_Management.Models;

[Table("FileInformation")]
public partial class FileInformation
{
    [Key]
    [Column("ID")]
    public int Id { get; set; }

    [Unicode(false)]
    public string FileName { get; set; } = null!;

    [Column(TypeName = "text")]
    public string FilePath { get; set; } = null!;

    public bool IsDelete { get; set; }

    [InverseProperty("File")]
    public virtual ICollection<AlbumCover> AlbumCovers { get; set; } = new List<AlbumCover>();
}

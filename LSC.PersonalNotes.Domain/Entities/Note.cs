using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace LSC.PersonalNotes.Domain.Entities;

[Index("CategoryId", Name = "IX_Notes_CategoryId")]
[Index("UserId", Name = "IX_Notes_UserId")]
public partial class Note
{
    [Key]
    public int Id { get; set; }

    [StringLength(100)]
    public string Title { get; set; } = null!;

    public string? Content { get; set; }

    public int CategoryId { get; set; }

    public int UserId { get; set; }

    public DateTime CreatedOn { get; set; }

    public DateTime? UpdatedOn { get; set; }

    [ForeignKey("CategoryId")]
    [InverseProperty("Notes")]
    public virtual Category Category { get; set; } = null!;

    [ForeignKey("UserId")]
    [InverseProperty("Notes")]
    public virtual UserProfile User { get; set; } = null!;
}

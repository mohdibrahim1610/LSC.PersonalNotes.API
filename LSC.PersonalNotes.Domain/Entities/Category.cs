using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace LSC.PersonalNotes.Domain.Entities;

[Index("UserId", Name = "IX_Categories_UserId")]
public partial class Category
{
    [Key]
    public int Id { get; set; }

    [StringLength(50)]
    public string Name { get; set; } = null!;

    public int UserId { get; set; }

    public DateTime CreatedOn { get; set; }

    [InverseProperty("Category")]
    public virtual ICollection<Note> Notes { get; set; } = new List<Note>();

    [ForeignKey("UserId")]
    [InverseProperty("Categories")]
    public virtual UserProfile User { get; set; } = null!;
}

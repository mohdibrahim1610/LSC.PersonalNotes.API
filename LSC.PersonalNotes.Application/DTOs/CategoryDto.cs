using System;

namespace LSC.PersonalNotes.Application.DTOs
{
    public class CategoryDto
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public int UserId { get; set; }
        public DateTime CreatedOn { get; set; }
    }
}

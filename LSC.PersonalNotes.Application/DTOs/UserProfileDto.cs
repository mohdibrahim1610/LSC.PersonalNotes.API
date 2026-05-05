using System;

namespace LSC.PersonalNotes.Application.DTOs
{
    public class UserProfileDto
    {
        public int UserId { get; set; }
        public string? DisplayName { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? Email { get; set; }
        public string? AdObjId { get; set; }
        public string? ProfileImageUrl { get; set; }
        public DateTime CreatedOn { get; set; }
    }
}

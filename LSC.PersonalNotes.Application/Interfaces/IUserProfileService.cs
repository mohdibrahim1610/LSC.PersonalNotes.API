using System.Collections.Generic;
using System.Threading.Tasks;
using LSC.PersonalNotes.Application.DTOs;

namespace LSC.PersonalNotes.Application.Interfaces
{
    public interface IUserProfileService
    {
        Task<IEnumerable<UserProfileDto>> GetAllAsync();
        Task<UserProfileDto?> GetByIdAsync(int id);
        Task<UserProfileDto> CreateAsync(UserProfileDto dto);
        Task<bool> UpdateAsync(int id, UserProfileDto dto);
        Task<bool> DeleteAsync(int id);
    }
}

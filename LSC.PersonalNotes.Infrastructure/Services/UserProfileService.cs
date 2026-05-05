using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using LSC.PersonalNotes.Application.DTOs;
using LSC.PersonalNotes.Application.Interfaces;
using LSC.PersonalNotes.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace LSC.PersonalNotes.Infrastructure.Services
{
    public class UserProfileService : IUserProfileService
    {
        private readonly PersonalNotesContext _db;

        public UserProfileService(PersonalNotesContext db)
        {
            _db = db;
        }

        public async Task<UserProfileDto> CreateAsync(UserProfileDto dto)
        {
            var entity = new UserProfile
            {
                DisplayName = dto.DisplayName ?? string.Empty,
                FirstName = dto.FirstName ?? string.Empty,
                LastName = dto.LastName ?? string.Empty,
                Email = dto.Email ?? string.Empty,
                AdObjId = dto.AdObjId ?? string.Empty,
                ProfileImageUrl = dto.ProfileImageUrl
            };

            _db.UserProfiles.Add(entity);
            await _db.SaveChangesAsync();

            dto.UserId = entity.UserId;
            dto.CreatedOn = entity.CreatedOn;
            return dto;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var entity = await _db.UserProfiles.FindAsync(id);
            if (entity == null) return false;
            _db.UserProfiles.Remove(entity);
            await _db.SaveChangesAsync();
            return true;
        }

        public async Task<IEnumerable<UserProfileDto>> GetAllAsync()
        {
            return await _db.UserProfiles
                .AsNoTracking()
                .Select(u => new UserProfileDto
                {
                    UserId = u.UserId,
                    DisplayName = u.DisplayName,
                    FirstName = u.FirstName,
                    LastName = u.LastName,
                    Email = u.Email,
                    AdObjId = u.AdObjId,
                    ProfileImageUrl = u.ProfileImageUrl,
                    CreatedOn = u.CreatedOn
                })
                .ToListAsync();
        }

        public async Task<UserProfileDto?> GetByIdAsync(int id)
        {
            var u = await _db.UserProfiles.AsNoTracking().FirstOrDefaultAsync(x => x.UserId == id);
            if (u == null) return null;
            return new UserProfileDto
            {
                UserId = u.UserId,
                DisplayName = u.DisplayName,
                FirstName = u.FirstName,
                LastName = u.LastName,
                Email = u.Email,
                AdObjId = u.AdObjId,
                ProfileImageUrl = u.ProfileImageUrl,
                CreatedOn = u.CreatedOn
            };
        }

        public async Task<bool> UpdateAsync(int id, UserProfileDto dto)
        {
            var entity = await _db.UserProfiles.FindAsync(id);
            if (entity == null) return false;
            entity.DisplayName = dto.DisplayName ?? entity.DisplayName;
            entity.FirstName = dto.FirstName ?? entity.FirstName;
            entity.LastName = dto.LastName ?? entity.LastName;
            entity.Email = dto.Email ?? entity.Email;
            entity.AdObjId = dto.AdObjId ?? entity.AdObjId;
            entity.ProfileImageUrl = dto.ProfileImageUrl ?? entity.ProfileImageUrl;
            _db.UserProfiles.Update(entity);
            await _db.SaveChangesAsync();
            return true;
        }
    }
}

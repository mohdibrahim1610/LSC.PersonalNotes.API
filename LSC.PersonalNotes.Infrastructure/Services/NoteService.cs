using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using LSC.PersonalNotes.Application.DTOs;
using LSC.PersonalNotes.Application.Interfaces;
using LSC.PersonalNotes.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace LSC.PersonalNotes.Infrastructure.Services
{
    public class NoteService : INoteService
    {
        private readonly PersonalNotesContext _db;

        public NoteService(PersonalNotesContext db)
        {
            _db = db;
        }

        public async Task<NoteDto> CreateAsync(NoteDto dto)
        {
            var entity = new Note
            {
                Title = dto.Title ?? string.Empty,
                Content = dto.Content,
                CategoryId = dto.CategoryId,
                UserId = dto.UserId
            };

            _db.Notes.Add(entity);
            await _db.SaveChangesAsync();

            dto.Id = entity.Id;
            dto.CreatedOn = entity.CreatedOn;
            return dto;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var entity = await _db.Notes.FindAsync(id);
            if (entity == null) return false;
            _db.Notes.Remove(entity);
            await _db.SaveChangesAsync();
            return true;
        }

        public async Task<IEnumerable<NoteDto>> GetAllAsync()
        {
            return await _db.Notes
                .AsNoTracking()
                .Select(n => new NoteDto
                {
                    Id = n.Id,
                    Title = n.Title,
                    Content = n.Content,
                    CategoryId = n.CategoryId,
                    UserId = n.UserId,
                    CreatedOn = n.CreatedOn,
                    UpdatedOn = n.UpdatedOn
                })
                .ToListAsync();
        }

        public async Task<NoteDto?> GetByIdAsync(int id)
        {
            var n = await _db.Notes.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
            if (n == null) return null;
            return new NoteDto
            {
                Id = n.Id,
                Title = n.Title,
                Content = n.Content,
                CategoryId = n.CategoryId,
                UserId = n.UserId,
                CreatedOn = n.CreatedOn,
                UpdatedOn = n.UpdatedOn
            };
        }

        public async Task<bool> UpdateAsync(int id, NoteDto dto)
        {
            var entity = await _db.Notes.FindAsync(id);
            if (entity == null) return false;
            entity.Title = dto.Title ?? entity.Title;
            entity.Content = dto.Content;
            entity.CategoryId = dto.CategoryId;
            entity.UserId = dto.UserId;
            entity.UpdatedOn = System.DateTime.UtcNow;
            _db.Notes.Update(entity);
            await _db.SaveChangesAsync();
            return true;
        }
    }
}

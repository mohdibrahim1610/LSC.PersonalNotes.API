using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using LSC.PersonalNotes.Application.DTOs;
using LSC.PersonalNotes.Application.Interfaces;
using LSC.PersonalNotes.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace LSC.PersonalNotes.Infrastructure.Services
{
    public class CategoryService : ICategoryService
    {
        private readonly PersonalNotesContext _db;

        public CategoryService(PersonalNotesContext db)
        {
            _db = db;
        }

        public async Task<CategoryDto> CreateAsync(CategoryDto dto)
        {
            var entity = new Category
            {
                Name = dto.Name ?? string.Empty,
                UserId = dto.UserId
            };

            _db.Categories.Add(entity);
            await _db.SaveChangesAsync();

            dto.Id = entity.Id;
            dto.CreatedOn = entity.CreatedOn;
            return dto;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var entity = await _db.Categories.FindAsync(id);
            if (entity == null) return false;
            _db.Categories.Remove(entity);
            await _db.SaveChangesAsync();
            return true;
        }

        public async Task<IEnumerable<CategoryDto>> GetAllAsync()
        {
            return await _db.Categories
                .AsNoTracking()
                .Select(c => new CategoryDto
                {
                    Id = c.Id,
                    Name = c.Name,
                    UserId = c.UserId,
                    CreatedOn = c.CreatedOn
                })
                .ToListAsync();
        }

        public async Task<CategoryDto?> GetByIdAsync(int id)
        {
            var c = await _db.Categories.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
            if (c == null) return null;
            return new CategoryDto
            {
                Id = c.Id,
                Name = c.Name,
                UserId = c.UserId,
                CreatedOn = c.CreatedOn
            };
        }

        public async Task<bool> UpdateAsync(int id, CategoryDto dto)
        {
            var entity = await _db.Categories.FindAsync(id);
            if (entity == null) return false;
            entity.Name = dto.Name ?? entity.Name;
            entity.UserId = dto.UserId;
            _db.Categories.Update(entity);
            await _db.SaveChangesAsync();
            return true;
        }
    }
}

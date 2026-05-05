using System.Collections.Generic;
using System.Threading.Tasks;
using LSC.PersonalNotes.Application.DTOs;

namespace LSC.PersonalNotes.Application.Interfaces
{
    public interface INoteService
    {
        Task<IEnumerable<NoteDto>> GetAllAsync();
        Task<NoteDto?> GetByIdAsync(int id);
        Task<NoteDto> CreateAsync(NoteDto dto);
        Task<bool> UpdateAsync(int id, NoteDto dto);
        Task<bool> DeleteAsync(int id);
    }
}

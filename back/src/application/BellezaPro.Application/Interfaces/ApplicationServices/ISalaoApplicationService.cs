using BellezaPro.Application.Dtos;
using FluentValidation.Results;

namespace BellezaPro.Application.Interfaces.ApplicationServices
{
    public interface ISalaoApplicationService
    {
        Task<ValidationResult> AddAsync(AddSalaoDto addSalaoDto);
        Task<ValidationResult> UpdateAsync(int id, UpdateSalaoDto updateSalaoDto);
        Task<ValidationResult> DeleteAsync(int id);
        Task<List<ListaSalaoDto>> GetAllAsync();
        Task<SalaoDto?> GetByIdAsync(int id);
    }
}

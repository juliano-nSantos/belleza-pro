using BellezaPro.Application.Dtos;
using FluentValidation.Results;

namespace BellezaPro.Application.Interfaces.ApplicationServices
{
    public interface IUnidadeApplicationService
    {
        Task<ValidationResult> AddAsync(AddUnidadeDto addUnidadeDto);
        Task<ValidationResult> UpdateAsync(int id, UpdateUnidadeDto updateUnidadeDto);
        Task<ValidationResult> DeleteAsync(int id);
        Task<List<ListaUnidadeDto>> GetAllAsync();
        Task<UnidadeDto?> GetByIdAsync(int id);
    }
}

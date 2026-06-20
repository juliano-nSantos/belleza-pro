using BellezaPro.Application.Dtos;
using FluentValidation.Results;

namespace BellezaPro.Application.Interfaces.ApplicationServices
{
    public interface IClienteApplicationService
    {
        Task<ValidationResult> AddAsync(AddClienteDto addClienteDto);
        Task<ValidationResult> UpdateAsync(int id, UpdateClienteDto updateClienteDto);
        Task<ValidationResult> DeleteAsync(int id);
        Task<List<ListaClienteDto>> GetAllAsync();
        Task<ClienteDto?> GetByIdAsync(int id);
    }
}

using BellezaPro.Domain.Entities;

namespace BellezaPro.Application.Interfaces.Repositories
{
    public interface IClienteRepository
    {
        Task<bool> AddAsync(Cliente cliente);
        Task<bool> UpdateAsync(Cliente cliente);
        Task<bool> DeleteAsync(int id);
        Task<List<Cliente>> GetAllAsync();
        Task<Cliente?> GetByIdAsync(int id);
    }
}

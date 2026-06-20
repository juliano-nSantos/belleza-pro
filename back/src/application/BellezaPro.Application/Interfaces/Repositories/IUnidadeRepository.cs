using BellezaPro.Domain.Entities;

namespace BellezaPro.Application.Interfaces.Repositories
{
    public interface IUnidadeRepository
    {
        Task<bool> AddAsync(Unidade unidade);
        Task<bool> UpdateAsync(Unidade unidade);
        Task<bool> DeleteAsync(int id);
        Task<List<Unidade>> GetAllAsync();
        Task<Unidade?> GetByIdAsync(int id);
    }
}

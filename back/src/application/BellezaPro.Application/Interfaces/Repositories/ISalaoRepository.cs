using BellezaPro.Domain.Entities;

namespace BellezaPro.Application.Interfaces.Repositories
{
    public interface ISalaoRepository
    {
        Task<bool> AddAsync(Salao salao);
        Task<bool> UpdateAsync(Salao salao);
        Task<bool> DeleteAsync(int id);
        Task<List<Salao>> GetAllAsync();
        Task<Salao?> GetByIdAsync(int id);
    }
}

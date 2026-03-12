namespace BellezaPro.Shared.Models
{
    public interface IUnitOfWork
    {
        Task<bool> CommitAsync();
    }
}

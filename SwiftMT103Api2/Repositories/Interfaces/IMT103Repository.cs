using SwiftMT103Api2.Models;

namespace SwiftMT103Api2.Repositories.Interfaces
{
    public interface IMT103Repository
    {
        Task<int> SaveAsync(MT103Message message);
        Task<MT103Message?> GetByIdAsync(int id);
        Task<IEnumerable<MT103Message>> GetAllAsync();
    }
}
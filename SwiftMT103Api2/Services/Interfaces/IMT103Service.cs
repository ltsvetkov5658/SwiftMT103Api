using SwiftMT103Api2.DTOs;

namespace SwiftMT103Api2.Services.Interfaces
{
    public interface IMT103Service
    {
        Task<MT103MessageDto> ProcessMessageAsync(string rawMessage);
        Task<MT103MessageDto?> GetByIdAsync(int id);
        Task<IEnumerable<MT103MessageDto>> GetAllAsync();
    }
}
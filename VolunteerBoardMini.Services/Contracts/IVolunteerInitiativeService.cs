
using VolunteerBoardMini.Services.DTOs.VolunteerInitiatives;

namespace VolunteerBoardMini.Services.Contracts
{
    public interface IVolunteerInitiativeService
    {
        Task<List<VolunteerInitiativeDto>> GetAllAsync();

        Task<bool> ExistsAsync(string name, string location);

        Task CreateAsync(VolunteerInitiativeCreateDto dto);
    }
}

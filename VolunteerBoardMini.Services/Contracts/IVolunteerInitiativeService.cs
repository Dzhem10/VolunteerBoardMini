
using VolunteerBoardMini.Data.Entities;
using VolunteerBoardMini.Services.DTOs.VolunteerInitiatives;

namespace VolunteerBoardMini.Services.Contracts
{
    public interface IVolunteerInitiativeService
    {
        List<VolunteerInitiativeDto> GetAllDtos();

        void Add(VolunteerInitiative initiative);
    }
}

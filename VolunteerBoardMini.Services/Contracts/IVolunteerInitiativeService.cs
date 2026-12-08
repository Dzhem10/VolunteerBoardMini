
using VolunteerBoardMini.Data.Entities;
using VolunteerBoardMini.Data.DTOs;

namespace VolunteerBoardMini.Services.Contracts
{
    public interface IVolunteerInitiativeService
    {
        List<VolunteerInitiativeDto> GetAllDtos();

        void Add(VolunteerInitiative initiative);
    }
}

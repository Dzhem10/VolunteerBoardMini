
using VolunteerBoardMini.Data.Data;
using VolunteerBoardMini.Data.Entities;
using VolunteerBoardMini.Services.Contracts;
using VolunteerBoardMini.Services.DTOs.VolunteerInitiatives;

namespace VolunteerBoardMini.Services
{
    public class VolunteerInitiativeService : IVolunteerInitiativeService
    {
        private readonly VolunteerBoardDbContext _context;

        public VolunteerInitiativeService(VolunteerBoardDbContext context)
        {
            _context = context;
        }

        public List<VolunteerInitiativeDto> GetAllDtos()
        {
            return _context.VolunteerInitiatives
                .Select(i => new VolunteerInitiativeDto
                {
                    Id = i.Id,
                    Name = i.Name,
                    Organizer = i.Organizer,
                    Location = i.Location,
                    RequiredVolunteers = i.RequiredVolunteers,
                    Description = i.Description
                })
                .ToList();
        }

        public void Add(VolunteerInitiative initiative)
        {
            _context.VolunteerInitiatives.Add(initiative);
            _context.SaveChanges();
        }
    }
}

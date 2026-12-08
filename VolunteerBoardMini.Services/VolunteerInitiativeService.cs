
using Microsoft.EntityFrameworkCore;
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

        public Task<List<VolunteerInitiativeDto>> GetAllAsync()
        {
            return _context.VolunteerInitiatives
                .OrderBy(i => i.Name)
                .Select(i => new VolunteerInitiativeDto
                {
                    Id = i.Id,
                    Name = i.Name,
                    Organizer = i.Organizer,
                    Location = i.Location,
                    RequiredVolunteers = i.RequiredVolunteers,
                    Description = i.Description
                })
                .ToListAsync();
        }

        public Task<bool> ExistsAsync(string name, string location)
        {
            var normalizedName = name.Trim().ToLower();
            var normalizedLocation = location.Trim().ToLower();

            return _context.VolunteerInitiatives.AnyAsync(i =>
                i.Name.ToLower() == normalizedName &&
                i.Location.ToLower() == normalizedLocation);
        }

        public async Task CreateAsync(VolunteerInitiativeCreateDto dto)
        {
            var initiative = new VolunteerInitiative
            {
                Name = dto.Name.Trim(),
                Organizer = dto.Organizer.Trim(),
                Location = dto.Location.Trim(),
                RequiredVolunteers = dto.RequiredVolunteers,
                Description = dto.Description.Trim()
            };

            _context.VolunteerInitiatives.Add(initiative);

            await _context.SaveChangesAsync();
        }
    }
}

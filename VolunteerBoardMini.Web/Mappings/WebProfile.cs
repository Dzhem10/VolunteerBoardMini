
using AutoMapper;
using VolunteerBoardMini.Services.DTOs.VolunteerInitiatives;
using VolunteerBoardMini.Web.ViewModels.VolunteerInitiatives;

namespace VolunteerBoardMini.Web.Mappings
{
    public class WebProfile : Profile
    {
        public WebProfile()
        {
            CreateMap<VolunteerInitiativeCreateViewModel,
                      VolunteerInitiativeCreateDto>();
        }
    }
}

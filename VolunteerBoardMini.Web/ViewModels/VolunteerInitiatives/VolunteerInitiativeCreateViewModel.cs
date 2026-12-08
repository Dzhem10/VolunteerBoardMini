
using System.ComponentModel.DataAnnotations;

using VolunteerBoardMini.Web.Validation.VolunteerInitiatives;

namespace VolunteerBoardMini.Web.ViewModels.VolunteerInitiatives
{
    public class VolunteerInitiativeCreateViewModel
    {
        [Required(ErrorMessage = "Името е задължително.")]
        [StringLength(100, MinimumLength = 3)]
        public string Name { get; set; } = string.Empty;


        [Required(ErrorMessage = "Организаторът е задължителен.")]
        [StringLength(100)]
        public string Organizer { get; set; } = string.Empty;


        [Required(ErrorMessage = "Местоположението е задължително.")]
        [StringLength(100)]
        public string Location { get; set; } = string.Empty;


        [Range(1, 1000,
            ErrorMessage = "Броят трябва да бъде между 1 и 1000.")]
        public int RequiredVolunteers { get; set; }


        [Required(ErrorMessage = "Описанието е задължително.")]
        [MinimumWordCount(5,
     ErrorMessage = "Описанието трябва да съдържа поне 5 думи.")]
        public string Description { get; set; } = string.Empty;
    }
}

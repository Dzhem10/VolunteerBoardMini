
using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using VolunteerBoardMini.Services.Contracts;
using VolunteerBoardMini.Services.DTOs.VolunteerInitiatives;
using VolunteerBoardMini.Web.ViewModels.VolunteerInitiatives;

namespace VolunteerBoardMini.Web.Controllers
{
    public class VolunteerInitiativesController : Controller
    {
        private readonly IVolunteerInitiativeService _service;
        private readonly IMapper _mapper;

        public VolunteerInitiativesController(
            IVolunteerInitiativeService service,
            IMapper mapper)
        {
            _service = service;
            _mapper = mapper;
        }

        public async Task<IActionResult> Index()
        {
            var initiatives = await _service.GetAllAsync();

            return View(initiatives);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View(new VolunteerInitiativeCreateViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            VolunteerInitiativeCreateViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            bool exists = await _service.ExistsAsync(
                model.Name,
                model.Location);

            if (exists)
            {
                ModelState.AddModelError(
                    string.Empty,
                    "Такава инициатива вече съществува.");

                return View(model);
            }

            var dto = _mapper.Map<VolunteerInitiativeCreateDto>(model);

            await _service.CreateAsync(dto);

            return RedirectToAction(nameof(Index));
        }
    }
}

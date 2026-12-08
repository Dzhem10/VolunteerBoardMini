
using Microsoft.AspNetCore.Mvc;
using VolunteerBoardMini.Data.Entities;
using VolunteerBoardMini.Services.Contracts;

namespace VolunteerBoardMini.Web.Controllers
{
    public class VolunteerInitiativesController : Controller
    {
        private readonly IVolunteerInitiativeService _service;

        public VolunteerInitiativesController(
            IVolunteerInitiativeService service)
        {
            _service = service;
        }

        public IActionResult Index()
        {
            var initiatives = _service.GetAllDtos();
            return View(initiatives);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(VolunteerInitiative initiative)
        {
            if (ModelState.IsValid)
            {
                _service.Add(initiative);
                return RedirectToAction(nameof(Index));
            }

            return View(initiative);
        }
    }
}

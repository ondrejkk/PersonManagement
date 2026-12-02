using Business.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Model.DTOs;
using System.Diagnostics;
using System.Text.Json;
using Web.Mapping;
using Web.Models;
using Web.Models.DataTables;

namespace Web.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly IPersonManager _personManager;
        private readonly IMapyCzService _places;

        public HomeController(
            ILogger<HomeController> logger,
            IMapyCzService places,
            IPersonManager personManager)
        {
            _logger = logger;
            _places = places;
            _personManager = personManager;
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }


        public IActionResult Index()
        {
            return View();
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> LoadPeople([FromBody] PersonTableRequest request)
        {
            var columnFilters = string.IsNullOrEmpty(request.ColumnFilters)
                ? new Dictionary<int, List<string>>()
                : JsonSerializer.Deserialize<Dictionary<int, List<string>>>(request.ColumnFilters);

            var result = await _personManager.GetPeopleAsync(
                new PersonSearchCriteria
                {
                    Start = request.Start,
                    PageSize = request.Length,
                    SortBy = request.SortColumnName,
                    SortDescending = request.SortDir == "desc",
                    Filters = PersonFilterMapper.MapFilters(columnFilters)
                });

            return Json(new DataTableResult<PersonListItemDto>
            {
                Draw = request.Draw,
                RecordsTotal = result.TotalCount,
                RecordsFiltered = result.FilteredCount,
                Data = result.Items
            });
        }

        [HttpGet]
        public IActionResult AddPerson()
        {
            return View("AddPerson", new PersonModel());
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddPerson(PersonModel personViewModel)
        {
            if (!ModelState.IsValid)
                return View(personViewModel);

            var personDto = PersonMapper.ToDto(personViewModel);

            await _personManager.InsertPersonAsync(personDto);

            return RedirectToAction("Index");
        }


        [HttpGet]
        public async Task<IActionResult> SearchAddress(string query)
        {
            var result = await _places.AutocompleteAsync(query);
            return Json(result);
        }


        [HttpGet]
        public async Task<IActionResult> EditPerson(int id)
        {
            var personDto = await _personManager.GetPersonAsync(id);

            if (personDto == null)
                return NotFound();

            var personModel = PersonMapper.ToModel(personDto);

            return PartialView("_EditPerson", personModel);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditPerson(PersonModel personViewModel)
        {
            if (!ModelState.IsValid)
                return PartialView("_EditPerson", personViewModel);

            var personDto = PersonMapper.ToDto(personViewModel);

            await _personManager.UpdatePersonAsync(personDto);

            return Json(new { success = true });
        }


        public async Task<IActionResult> Detail(int id)
        {
            var personDto = await _personManager.GetPersonAsync(id);

            if (personDto == null)
                return NotFound();

            var personModel = PersonMapper.ToModel(personDto);

            return View(personModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeletePerson(int id)
        {
            await _personManager.DeletePersonAsync(id);

            return Json(new { success = true });
        }


    }
}


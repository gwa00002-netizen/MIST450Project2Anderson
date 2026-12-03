using Microsoft.AspNetCore.Mvc;
using MIST450Project2Anderson.Data;
using MIST450Project2Anderson.Models;
using MIST450Project2Anderson.Services;

namespace MIST450Project2Anderson.Controllers
{
    public class SkiTripController : Controller
    {
        private readonly SnowCastDbContext _context;
        private readonly INOAAWeatherService _weatherService;

        public SkiTripController(SnowCastDbContext context, INOAAWeatherService weatherService)
        {
            _context = context;
            _weatherService = weatherService;
        }

        // List all trips + search
        public IActionResult Index(string? searchTerm)
        {
            var trips = _context.SkiTrips.ToList();

            if (!string.IsNullOrEmpty(searchTerm))
            {
                trips = trips.Where(t => t.TripName.Contains(searchTerm, StringComparison.OrdinalIgnoreCase)
                                      || t.ResortName.Contains(searchTerm, StringComparison.OrdinalIgnoreCase)
                                      || t.City.Contains(searchTerm, StringComparison.OrdinalIgnoreCase))
                             .ToList();
            }

            ViewData["SearchTerm"] = searchTerm;
            return View(trips);
        }

        // One trip + NOAA weather + gear suggestions
        public async Task<IActionResult> Details(int id)
        {
            var trip = _context.SkiTrips.Find(id);
            if (trip == null) return NotFound();

            try
            {
                WeatherData weather = await _weatherService.GetWeatherAsync(trip.City);
                ViewBag.Weather = weather;
                ViewBag.Suggestions = GetGearSuggestions(weather);
            }
            catch (Exception)
            {
                ViewBag.WeatherError = "Weather is not available for this city right now.";
            }

            return View(trip);
        }

        // Entrepreneurial part: suggest gear to buy/rent based on the weather
        private List<string> GetGearSuggestions(WeatherData weather)
        {
            var suggestions = new List<string>();
            string forecast = weather.Forecast.ToLower();

            if (forecast.Contains("snow"))
                suggestions.Add("Powder ski rental - $45/day (fresh snow in the forecast!)");
            if (forecast.Contains("rain"))
                suggestions.Add("Waterproof jacket - $120 (rain expected)");
            if (forecast.Contains("sunny") || forecast.Contains("clear"))
                suggestions.Add("Sunscreen and goggles - $40 (sunny day on the snow)");
            if (weather.Temperature <= 20)
                suggestions.Add("Heated gloves - $89 (it's going to be cold)");
            if (suggestions.Count == 0)
                suggestions.Add("Lift ticket - $89 (good day to ski!)");

            return suggestions;
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(SkiTrip trip)
        {
            _context.SkiTrips.Add(trip);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            var trip = _context.SkiTrips.Find(id);
            return View(trip);
        }

        [HttpPost]
        public IActionResult Edit(SkiTrip trip)
        {
            _context.SkiTrips.Update(trip);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult Delete(int id)
        {
            var trip = _context.SkiTrips.Find(id);
            return View(trip);
        }

        [HttpPost, ActionName("Delete")]
        public IActionResult DeleteConfirmed(int id)
        {
            var trip = _context.SkiTrips.Find(id);
            if (trip != null)
            {
                _context.SkiTrips.Remove(trip);
                _context.SaveChanges();
            }
            return RedirectToAction("Index");
        }
    }
}

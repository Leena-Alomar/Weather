using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;
using System.Text.Json;
using WeatherApp.Models;
using WeatherApp.Services;



namespace WeatherApp.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
 

    
        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
 

        }

        public IActionResult Index()
        {
            return View();
        }

        //public IActionResult History()
        //{
        //    return View();
        //}

        public IActionResult Weather()
        {
            return View();
        }

        public IActionResult Page1()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Page1(string Username, string Password)
        {
            return RedirectToAction("Weather");
        }

            public static class WeatherStorage
        {
            public static List<WeatherForcast> SavedWeather = new List<WeatherForcast>();
        }


        public IActionResult ValidateUser(User model)
        {

            return RedirectToAction("Weather");
        }


        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
        [HttpGet]
        public async Task<IActionResult> Weather(string city)
        {
            if (string.IsNullOrEmpty(city))
                return View();

            string apiKey = "c1a1675d2b8b1ff448a55eeee841eb74";
            string url = $"https://api.openweathermap.org/data/2.5/weather?q={city}&appid={apiKey}&units=metric";

            using (var client = new HttpClient())
            {
                var response = await client.GetAsync(url);
                if (!response.IsSuccessStatusCode)
                {
                    ViewBag.Error = "Could not retrieve weather data.";
                    return View();
                }

                var json = await response.Content.ReadAsStringAsync();
                using var doc = JsonDocument.Parse(json);
                var main = doc.RootElement.GetProperty("main");

                var model = new WeatherForcast
                {
                    City = city,
                    TemperatureMin = main.GetProperty("temp_min").GetSingle(),
                    TemperatureMax = main.GetProperty("temp_max").GetSingle(),
                    Humidity = main.GetProperty("humidity").GetInt32()
                };

                WeatherStorage.SavedWeather.Add(model);

                return View(model);
            }
        }



        [HttpGet]
        public IActionResult History()
        {
            var records = WeatherStorage.SavedWeather;

            if (records == null)
            {
                ViewBag.Message = "There is no Data To be Shown";
                return View();
            }

            return View(records);
        }


    }
}

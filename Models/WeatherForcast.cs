using System.ComponentModel.DataAnnotations;

namespace WeatherApp.Models
{
    public class WeatherForcast
    {
        public int Id { get; set; }
        [Required]
        public string City { get; set; }
        public int Humidity { get; set; }
        public float TemperatureMin { get; set; }
        public float TemperatureMax { get; set; }
        public DateTime TodayDate { get; set; }
        public string Username { get; set; }
    }
}

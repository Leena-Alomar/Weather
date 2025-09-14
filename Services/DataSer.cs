using WeatherApp.Models;
namespace WeatherApp.Services
{
    public interface DataSer
    {
        bool ValidateUser(string username, string password);
        void ViewWeatherInfo(WeatherForcast result, string username);

    }
}

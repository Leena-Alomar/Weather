using System.Security.Cryptography;
using System.Text;
namespace WeatherApp.Services
{
    public class PasswordEnc
    {
        public static string HashedPass(string password)
        {
            using (SHA256 sha = SHA256.Create())
            {
                byte[] arr1 = sha.ComputeHash(Encoding.UTF8.GetBytes(password));
                return Convert.ToBase64String(arr1);
            }
        }
    }
}

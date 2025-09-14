using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WeatherApp.Models
{
    public class User
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Your Username cannot be Empty !")]
        [Column(TypeName = "varchar(100)")]
        public required string UserName { get; set; }

        [Required(ErrorMessage = "Your Password cannot be Empty !")]
        [Column(TypeName = "varchar(100)")]
        public required string Password { get; set; }
    }
}

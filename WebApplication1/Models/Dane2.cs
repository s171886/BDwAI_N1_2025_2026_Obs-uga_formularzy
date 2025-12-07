using System.ComponentModel.DataAnnotations;

namespace WebApplication1.Models
{
    public class Dane2
    {
        [Required(ErrorMessage = "Proszę podaj Imie")]
        public string Imie { get; set; }
        
        [Required(ErrorMessage = "Proszę podaj Email")]
        [RegularExpression(".+\\@.+\\.[a-z]{2,3}")]
        public string Email { get; set; }
        
        [Required(ErrorMessage = "Proszę podaj Temat")]
        public string Temat { get; set; }
        
        [Required(ErrorMessage = "Proszę podaj Treść wiadomości")]
        [MinLength(10), MaxLength(50)]
        public string Tresc { get; set; }
    }
}

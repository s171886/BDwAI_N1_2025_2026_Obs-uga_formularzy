using System.ComponentModel.DataAnnotations;

namespace WebApplication1.Models
{
    public class DaneRejestracja
    {
        public enum Miasta
        {
            Kraków = 0,
            Myślenice = 1,
            Szczecin = 2,
            Warszawa = 3,
            Wrocław = 4
        }

        [MinLength(2)]
        [Required(ErrorMessage = "Proszę podaj Imię")]
        public string Imie { get; set; }

        [MinLength(2)]
        [Required(ErrorMessage = "Proszę podaj Nazwisko")]
        public string Nazwisko { get; set; }

        [EmailAddress]
        [Required(ErrorMessage = "Proszę podaj Email")]
        public string Email { get; set; }

        [MinLength(8, ErrorMessage = "Hasło musi mieć co najmniej 8 znaków")]
        [Required(ErrorMessage = "Proszę podać Hasło")]
        [RegularExpression(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d).+$", ErrorMessage = "Hasło musi zawierać co najmniej jedną małą literę, jedną wielką literę i jedną cyfrę.")]
        public string Haslo { get; set; }

        [Required(ErrorMessage = "Proszę powtórz Hasło")]
        [Compare("Haslo", ErrorMessage = "Hasła muszą być identyczne")]
        public string Haslo2 { get; set; }

        [Phone(ErrorMessage = "Podaj prawidłowy numer telefonu")]
        [RegularExpression(@"^(\+48)?\s?[0-9]{9}$", ErrorMessage = "Podaj prawidłowy numer telefonu")]
        [Required(ErrorMessage = "Proszę podaj Telefon")]
        public string Telefon { get; set; }

        [Range(10, 80, ErrorMessage = "Podaj wiek w przedziale 10–80 lat")]
        [Required(ErrorMessage = "Proszę podaj wiek")]
        public int Wiek { get; set; }

        [Required(ErrorMessage = "Proszę wybierz Miasto")]
        public Miasta Miasto { get; set; }
    }
}

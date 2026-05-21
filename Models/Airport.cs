using System.ComponentModel.DataAnnotations;

namespace TravelApp.Models;

public class Airport
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Аэропорттун атын жазуу милдеттүү")]
    [StringLength(100, MinimumLength = 3, ErrorMessage = "Аэропорттун аты 3-100 символ болушу керек")]
    [Display(Name = "Аэропорттун аты")]
    public string Name { get; set; }

    [Required(ErrorMessage = "Кодду жазуу милдеттүү")]
    [StringLength(3, MinimumLength = 3, ErrorMessage = "Код так 3 символ болушу керек (мисалы, FRU)")]
    [Display(Name = "Коду (IATA)")]
    public string Code { get; set; }

    [Required(ErrorMessage = "Шаардын атын жазуу милдеттүү")]
    [StringLength(50, ErrorMessage = "Шаардын аты 50 символдон ашпашы керек")]
    [Display(Name = "Шаар")]
    public string City { get; set; }
}

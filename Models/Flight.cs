using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TravelApp.Models;

public class Flight
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Рейстин номерин жазуу милдеттүү")]
    [Display(Name = "Рейстин номери")]
    public string FlightNumber { get; set; }

    [Required(ErrorMessage = "Учуп кетүүчү аэропортту тандоо милдеттүү")]
    [Display(Name = "Каяктан")]
    public int DepartureAirportId { get; set; }
    public Airport DepartureAirport { get; set; }

    [Required(ErrorMessage = "Келип түшүүчү аэропортту тандоо милдеттүү")]
    [Display(Name = "Каякка")]
    public int ArrivalAirportId { get; set; }
    public Airport ArrivalAirport { get; set; }

    [Required(ErrorMessage = "Убакытты көрсөтүү милдеттүү")]
    [Display(Name = "Учуу убактысы")]
    public DateTime DepartureTime { get; set; }

    [Required(ErrorMessage = "Баасын жазуу милдеттүү")]
    [Range(0.01, 1000000.00, ErrorMessage = "Баасы 0дөн чоң болушу керек")]
    [Column(TypeName = "decimal(18, 2)")]
    [Display(Name = "Баасы ($)")]
    public decimal Price { get; set; }
}
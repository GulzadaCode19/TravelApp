using System;
using System.ComponentModel.DataAnnotations;

namespace TravelApp.Models;

public class Booking
{
    public int Id { get; set; }
    public int FlightId { get; set; }
    public Flight Flight { get; set; }

    [Required(ErrorMessage = "Аты-жөнүңүздү жазуу милдеттүү")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "Атыңыз өтө кыска же узун")]
    [Display(Name = "Жүргүнчүнүн аты-жөнү")]
    public string PassengerName { get; set; }

    [Required(ErrorMessage = "Почтаңызды жазуу милдеттүү")]
    [EmailAddress(ErrorMessage = "Туура эмес почта форматы")]
    [Display(Name = "Электрондук почта")]
    public string PassengerEmail { get; set; }

    [Display(Name = "Брондолгон убакыт")]
    public DateTime BookingDate { get; set; }
}
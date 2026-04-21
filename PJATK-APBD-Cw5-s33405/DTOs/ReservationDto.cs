using System.ComponentModel.DataAnnotations;
using PJATK_APBD_Cw5_s33405.Enums;

namespace PJATK_APBD_Cw5_s33405.DTOs;

public class ReservationDto
{
    [MaxLength(100), Required] public DateTime Date { get; set; } = new DateTime();
    [Required] public Status Status { get; set; }
    [Required] public int roomId { get; set; }
}
using System.ComponentModel.DataAnnotations;
using PJATK_APBD_Cw5_s33405.Enums;

namespace PJATK_APBD_Cw5_s33405.DTOs;

public class ReservationDto
{
    [MaxLength(100), Required] public DateTime Date { get; set; } = new DateTime();
    [Required] public Status Status { get; set; }
    [Required] public int RoomId { get; set; }
    [MaxLength(100), Required] public string OrganizationName { get; set; } = string.Empty;
    [MaxLength(100), Required] public string Topic { get; set; } = string.Empty;
    [Required] public int StartHour { get; set; }
    [Required] public int endHour { get; set; }
}
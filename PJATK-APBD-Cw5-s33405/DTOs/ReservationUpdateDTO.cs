using System.ComponentModel.DataAnnotations;
using PJATK_APBD_Cw5_s33405.Enums;

namespace PJATK_APBD_Cw5_s33405.DTOs;

public class ReservationUpdateDto
{
    [Required] public int StartHour { get; set; }
    [Required] public int EndHour { get; set; }
    [Required] public Status Status { get; set; }
}
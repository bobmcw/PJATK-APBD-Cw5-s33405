using System.ComponentModel.DataAnnotations;

namespace PJATK_APBD_Cw5_s33405.DTOs;

public class RoomDto
{
    [MaxLength(100), Required] public string Name { get; set; } = string.Empty;
    [Required] public int BuildingCode { get; set; } = 0;
    [Required] public int Floor { get; set; } = 0;
    [Required] public int Capacity { get; set; } = 0;
    [Required] public bool HasProjector { get; set; } = false;
}
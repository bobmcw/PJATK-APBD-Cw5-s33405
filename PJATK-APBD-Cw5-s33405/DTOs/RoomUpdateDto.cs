using System.ComponentModel.DataAnnotations;

namespace PJATK_APBD_Cw5_s33405.DTOs;

public class RoomUpdateDto
{
    [MaxLength(100), Required] public string Name { get; set; } = string.Empty;
    [Required] public bool HasProjector { get; set; } = false;
}
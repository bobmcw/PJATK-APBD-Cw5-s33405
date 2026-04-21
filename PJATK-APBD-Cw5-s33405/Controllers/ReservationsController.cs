using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using PJATK_APBD_Cw5_s33405.Enums;
using PJATK_APBD_Cw5_s33405.Models;

namespace PJATK_APBD_Cw5_s33405.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ReservationsController : ControllerBase
{
    private static List<Reservation> _reservations =
    [
        new Reservation("Pjatk", "Database", DateTime.Today, 13, 20, Status.Confirmed),
        new Reservation("WSB Merito", "XD", DateTime.Today, 11, 12, Status.Confirmed),
        new Reservation("Prostokatny stol z dirta", "Gaming", DateTime.Today, 1, 23, Status.Confirmed),
    ];

    [HttpGet]
    public ActionResult<IEnumerable<Reservation>> Get()
    {
        return _reservations;
    }

    [HttpGet("{id:int}")]
    public ActionResult<Reservation> GetById(int id)
    {
        var reservation = _reservations.Where(r => r.Id == id).FirstOrDefault();
        if (reservation is null)
        {
            return NotFound($"no reservation with if {id}");
        }

        return Ok(reservation);
    }
}
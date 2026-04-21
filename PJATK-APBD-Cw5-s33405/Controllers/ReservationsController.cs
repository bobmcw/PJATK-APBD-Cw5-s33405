using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using PJATK_APBD_Cw5_s33405.DTOs;
using PJATK_APBD_Cw5_s33405.Enums;
using PJATK_APBD_Cw5_s33405.Models;

namespace PJATK_APBD_Cw5_s33405.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ReservationsController : ControllerBase
{
    private static List<Reservation> _reservations =
    [
        new Reservation(1, "Pjatk", "Database", DateTime.Today, 13, 20, Status.Canceled),
        new Reservation(2, "WSB Merito", "XD", DateTime.Today, 11, 12, Status.Planned),
        new Reservation(3, "Prostokatny stol z dirta", "Gaming", DateTime.Today, 1, 23, Status.Confirmed),
    ];

    [HttpGet]
    public ActionResult<IEnumerable<Reservation>> Get([FromQuery] DateTime? date, Status? status, int? roomId)
    {
        var reservations = _reservations;
        if (date is not null)
        {
            reservations = reservations.Where(r => r.Date == date).ToList();
        }

        if (status is not null)
        {
            reservations = reservations.Where(r => r.Status == status).ToList();
        }

        if (roomId is not null)
        {
            reservations = _reservations.Where(r => r.RoomId == roomId).ToList();
        }
        return reservations;
    }

    [HttpGet("{id:int}")]
    public ActionResult<Reservation> GetById(int id)
    {
        var reservation = _reservations.FirstOrDefault(r => r.Id == id);
        if (reservation is null)
        {
            return NotFound($"no reservation with if {id}");
        }

        return Ok(reservation);
    }

    [HttpPost]
    public ActionResult Post(ReservationDto dto)
    {
        var reservation = new Reservation(dto.RoomId, dto.OrganizationName, dto.Topic, dto.Date, dto.StartHour,
            dto.endHour, dto.Status);
        _reservations.Add(reservation);
        return CreatedAtAction(nameof(GetById), new { id = reservation.Id }, reservation);
    }

    [HttpPut("{id:int}")]
    public ActionResult Put(int id, ReservationUpdateDto dto)
    {
        var reservation = _reservations.FirstOrDefault(r => r.Id == id);
        if (reservation is null)
        {
            return NotFound($"no reservation with id {id}");
        }

        reservation.StartHour = dto.StartHour;
        reservation.EndHour = dto.EndHour;
        reservation.Status = dto.Status;
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public ActionResult Delete(int id)
    {
        var reservation = _reservations.FirstOrDefault(r => r.Id == id);
        if (reservation is null)
        {
            return NotFound($"no reservation with id {id}");
        }

        _reservations.Remove(reservation);
        return NoContent();
    }
    
}
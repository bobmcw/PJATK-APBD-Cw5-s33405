using Microsoft.AspNetCore.Mvc;
using PJATK_APBD_Cw5_s33405.DTOs;
using PJATK_APBD_Cw5_s33405.Models;

namespace PJATK_APBD_Cw5_s33405.Controllers;

[ApiController]
[Route("api/[controller]")]
public class RoomsController : ControllerBase
{
    private static List<Room> _rooms =
    [
        new Room("Classroom", 100, 2, 30, true),
        new Room("Conference room", 101, 0, 100, false),
        new Room("Auditorium", 102, 1, 300, true)
    ];
    
    [HttpGet]
    public IEnumerable<Room> Get([FromQuery] int? minCapacity, [FromQuery] bool? hasProjector, [FromQuery] bool? activeOnly)
    {
        var rooms = _rooms;
        if (hasProjector ?? false)
        {
            rooms = rooms.Where(r => r.HasProjector).ToList();
        }

        if (activeOnly ?? false)
        {
            rooms = rooms.Where(r => r.IsActive).ToList();
        }

        return rooms.Where(r => r.Capacity > (minCapacity ?? 0)).ToList();
    }

    [HttpGet("{id:int}")]
    public ActionResult<Room> GetById(int id)
    {
        return Ok(_rooms.First(r => r.Id == id));
    }

    [HttpGet("building/{id:int}")]
    public ActionResult<IEnumerable<Room>> GetFromBuilding(int id)
    {
       var rooms = _rooms.Where(r => r.BuildingCode == id).ToList();
       return Ok(rooms);
    }

    [HttpPost]
    public ActionResult Add(RoomDto dto)
    {
        var room = new Room(dto.Name, dto.BuildingCode, dto.Floor, dto.Capacity, dto.HasProjector);
        _rooms.Add(room);
        return CreatedAtAction(nameof(GetById), new { id = room.Id }, room);
    }

    [HttpPut("{id:int}")]
    public ActionResult Put(int id, RoomUpdateDto dto)
    {
        var room = _rooms.FirstOrDefault(e => e.Id == id);
        if (room is null)
        {
            return NotFound($"Room with id {id} not found");
        }

        room.Name = dto.Name;
        room.HasProjector = dto.HasProjector;
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public ActionResult Delete(int id)
    {
        var room = _rooms.FirstOrDefault(r => r.Id == id);
        if (room is null)
        {
            return NotFound($"Room with id {id} not found");
        }

        _rooms.Remove(room);
        return NoContent();
    }
}
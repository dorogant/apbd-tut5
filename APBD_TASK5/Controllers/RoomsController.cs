using APBD_TASK5.Models;
using Microsoft.AspNetCore.Mvc;

namespace APBD_TASK5.Controllers;

[ApiController]
[Route("api/[controller]")]
public class RoomsController : ControllerBase
{
    [HttpGet]
    public ActionResult<List<Room>> GetAll(
        [FromQuery] int? minCapacity ,
        [FromQuery] bool? hasProjector,
        [FromQuery] bool? isActive)
    {
        var rooms = DataStore.Rooms.AsEnumerable();

        if (minCapacity.HasValue && minCapacity.Value > 0)
            rooms = rooms.Where(r => r.Capacity >= minCapacity.Value);
        if (hasProjector.HasValue)
            rooms = rooms.Where(r => r.HasProjector == hasProjector.Value);
        if (isActive.HasValue)
            rooms = rooms.Where(r => r.IsActive == isActive.Value);
        
        return Ok(rooms.ToList());
    }

    [HttpGet("building/{buildingCode}")]
    public ActionResult<List<Room>> GetRoomsFromBuilding(string buildingCode)
    {
        var rooms = DataStore.Rooms.AsEnumerable();
        if (!string.IsNullOrEmpty(buildingCode))
            rooms = rooms
                .Where(r => r.BuildingCode.Equals(buildingCode, StringComparison.OrdinalIgnoreCase))
                .ToList();
        return Ok(rooms);
    }

    [HttpGet("{id:int}")]
    public ActionResult<Room> GetById(int id)
    {
        var room = DataStore.Rooms.FirstOrDefault(r => r.Id == id);
        if (room == null)
        {
            return NotFound($"Room with id {id} not found");
        }
        return Ok(room);
    }
    
    [HttpPut("{id:int}")]
    public ActionResult<Room> UpdateRoom(int id, Room updatedRoom)
    {
        var room = DataStore.Rooms.FirstOrDefault(r => r.Id == id);
        if (room == null)
            return NotFound($"Room with id {id} not found");
        
        room.Name = updatedRoom.Name;
        room.Capacity = updatedRoom.Capacity;
        room.Floor = updatedRoom.Floor;
        room.BuildingCode = updatedRoom.BuildingCode;
        room.IsActive = updatedRoom.IsActive;
        room.HasProjector = updatedRoom.HasProjector;
        
        return Ok(room);
    }
    [HttpDelete("{id:int}")]
    public ActionResult<Room> DeleteRoom(int id)
    {
        var room = DataStore.Rooms.FirstOrDefault(r => r.Id == id);
        if (room == null)
            return NotFound($"Room with id {id} not found");

        var hasReservations = DataStore.Reservations.Any(r => r.RoomId == id);
        if (hasReservations)
            return Conflict("Room cannot be deleted because it has existing reservations");

        DataStore.Rooms.Remove(room);
        return Ok(room);
    }

    [HttpPost]
    public ActionResult<Room> CreateRoom(Room room)
    {
        room.Id = DataStore.NextRoomId;
        DataStore.Rooms.Add(room);
        return CreatedAtAction(nameof(GetById), new {id = room.Id}, room);
    }
}
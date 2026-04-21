using APBD_TASK5.Models;
using Microsoft.AspNetCore.Mvc;

namespace APBD_TASK5.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ReservationsController : ControllerBase
{
    [HttpGet]
    public ActionResult<List<Reservation>> GetAll(
        [FromQuery] int? roomId,
        [FromQuery] DateTime? date,
        [FromQuery] string? status)
    {
        var reservations = DataStore.Reservations.AsEnumerable();
        if (roomId.HasValue)
            reservations = reservations.Where(r => r.RoomId == roomId.Value);
        if (date.HasValue)
            reservations = reservations.Where(r => r.Date == DateOnly.FromDateTime(date.Value));
        if (status != null)
            reservations = reservations.Where(r => r.Status.Equals(status, StringComparison.OrdinalIgnoreCase));
        return Ok(reservations.ToList());
    }
    
    [HttpGet("{id:int}")]
    public ActionResult<List<Reservation>> GetById(int id)
    {
        var reservation = DataStore.Reservations.FirstOrDefault(r => r.Id == id);
        if (reservation == null)
            return NotFound($"Room with id {id} not found");
        
        return Ok(reservation);
    }
    
    [HttpPost]
    public ActionResult<Reservation> CreateReservation(Reservation reservation)
    {
        var room = DataStore.Rooms.FirstOrDefault(r => r.Id == reservation.RoomId);
        if (room == null)
            return NotFound($"Room with id {reservation.RoomId} not found");
        if (!room.IsActive)
            return Conflict("Room is inactive and cannot be reserved");

        var overlap = DataStore.Reservations.Any(r =>
            r.RoomId == reservation.RoomId &&
            r.Date == reservation.Date &&
            r.StartTime < reservation.EndTime &&
            reservation.StartTime < r.EndTime);
        if (overlap)
            return Conflict("Reservation overlaps with an existing one");

        reservation.Id = DataStore.NextReservationId;
        DataStore.Reservations.Add(reservation);
        return CreatedAtAction(nameof(GetById), new { id = reservation.Id }, reservation);
    }

    [HttpPut("{id:int}")]
    public ActionResult<Reservation> UpdateReservation(int id, Reservation updatedReservation)
    {
        var reservation = DataStore.Reservations.FirstOrDefault(r => r.Id == id);
        if (reservation == null)
            return NotFound($"Reservation with id {id} not found");
        reservation.OrganizerName = updatedReservation.OrganizerName;
        reservation.Topic = updatedReservation.Topic;
        reservation.Date = updatedReservation.Date;
        reservation.StartTime = updatedReservation.StartTime;
        reservation.EndTime = updatedReservation.EndTime;
        reservation.Status = updatedReservation.Status;
        reservation.RoomId = updatedReservation.RoomId;
        return Ok(reservation);
    }
    
    [HttpDelete("{id:int}")]
    public ActionResult<Reservation> DeleteReservation(int id)
    {
        var reservation = DataStore.Reservations.FirstOrDefault(r => r.Id == id);
        if (reservation == null)
            return NotFound($"Reservation with id {id} not found");
        
        DataStore.Reservations.Remove(reservation);
        return Ok(reservation);
    }
}
using Microsoft.AspNetCore.Mvc;
using WebApplication1.DTOs;
using WebApplication1.Enums;
using WebApplication1.Models;

namespace WebApplication1.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ReservationsController:ControllerBase
{
    public static List<Reservation> Reservations =
    [
        new Reservation
        {
            Id = 1,
            RoomId = 23,
            OrganizerName = "Smith",
            Topic = "ok",
            Date = new DateTime(2026, 5, 10),
            StartTime = new DateTime(2026, 5, 10, 10, 0, 0),
            EndTime = new DateTime(2026, 5, 10, 11, 0, 0),
            Status = Status.Confirmed
        },
        new Reservation
        {
            Id = 2,
            RoomId = 54,
            OrganizerName = "Blond",
            Topic = "so so",
            Date = new DateTime(2026, 5, 11),
            StartTime = new DateTime(2026, 5, 11, 13, 30, 0),
            EndTime = new DateTime(2026, 5, 11, 14, 30, 0),
            Status = Status.Cancelled
        },
        new Reservation
        {
            Id = 3,
            RoomId = 67,
            OrganizerName = "TTT",
            Topic = "no",
            Date = new DateTime(2026, 5, 12),
            StartTime = new DateTime(2026, 5, 12, 9, 0, 0),
            EndTime = new DateTime(2026, 5, 12, 10, 30, 0),
            Status = Status.Planned
        },
        new Reservation
        {
            Id = 4,
            RoomId = 65,
            OrganizerName = "cappucina",
            Topic = "oki",
            Date = new DateTime(2026, 5, 13),
            StartTime = new DateTime(2026, 5, 13, 15, 0, 0),
            EndTime = new DateTime(2026, 5, 13, 16, 0, 0),
            Status = Status.Planned
        }
    ];
    
    [HttpGet]
    public IActionResult GetByQuery(
        [FromQuery] int? id,
        [FromQuery] int? roomId,
        [FromQuery] string? organizerName,
        [FromQuery] string? topic,
        [FromQuery] DateTime? date,
        [FromQuery] DateTime? startTime,
        [FromQuery] DateTime? endTime,
        [FromQuery] Status? status)
    {
        var result = Reservations
            .Where(r =>
                (!id.HasValue || r.Id == id.Value) &&
                (!roomId.HasValue || r.RoomId == roomId.Value) &&
                (string.IsNullOrEmpty(organizerName) || r.OrganizerName.ToLower().Contains(organizerName.ToLower())) &&
                (string.IsNullOrEmpty(topic) || r.Topic.ToLower().Contains(topic.ToLower())) &&
                (!date.HasValue || r.Date.Date == date.Value.Date) &&
                (!startTime.HasValue || r.StartTime >= startTime.Value) &&
                (!endTime.HasValue || r.EndTime <= endTime.Value) &&
                (!status.HasValue || r.Status == status.Value)
            )
            .Select(r => new ReservationDto
            {
                Id = r.Id,
                RoomId = r.RoomId,
                OrganizerName = r.OrganizerName,
                Topic = r.Topic,
                Date = r.Date,
                StartTime = r.StartTime,
                EndTime = r.EndTime,
                Status = r.Status
            })
            .ToList();

        return Ok(result);
    }

    [HttpGet("{id:int}")]
    public IActionResult GetById(int id)
    {
        var reservation = Reservations.FirstOrDefault(e=>e.Id == id);
        if (reservation == null)
        {
            return NotFound("Reservation not found");
        }

        return Ok(new ReservationDto
        {
            Id = reservation.Id,
            RoomId = reservation.RoomId,
            OrganizerName = reservation.OrganizerName,
            Topic = reservation.Topic,
            Date = reservation.Date,
            StartTime = reservation.StartTime,
            EndTime = reservation.EndTime,
            Status = reservation.Status
        });
    }

    [HttpPost]
    public IActionResult Post([FromBody] ReservationDto dto)
    {
        
        if (RoomsController.ExistsRoom(dto.RoomId))
            return NotFound("Room does not exist.");
        
        if (RoomsController.IsActiveRoom(dto.RoomId))
            return Conflict("Room is inactive.");
        
        bool conflict = Reservations.Any(r =>
            r.RoomId == dto.RoomId &&
            r.Date.Date == dto.Date.Date &&
            dto.StartTime < r.EndTime &&
            dto.EndTime > r.StartTime
        );

        if (conflict)
            return Conflict("Reservation overlaps with existing reservation.");

        var reservation = new Reservation
        {
            Id = dto.Id,
            RoomId = dto.RoomId,
            OrganizerName = dto.OrganizerName,
            Topic = dto.Topic,
            Date = dto.Date,
            StartTime = dto.StartTime,
            EndTime = dto.EndTime,
            Status = dto.Status
        };

        Reservations.Add(reservation);

        return CreatedAtAction(nameof(Post), new { id = reservation.Id }, reservation);
    }

    [HttpPut]
    public IActionResult Put([FromBody] ReservationDto reservationDto)
    {
        var reservation = Reservations.FirstOrDefault(e => e.Id == reservationDto.Id);
        if (reservation == null)
            return NotFound("Reservation not found");
        Reservations.Remove(reservation);
        Reservations.Add(new Reservation
        {
            Id = reservationDto.Id,
            RoomId = reservationDto.RoomId,
            OrganizerName = reservationDto.OrganizerName,
            Topic = reservationDto.Topic,
            Date = reservationDto.Date,
            StartTime = reservationDto.StartTime,
            EndTime = reservationDto.EndTime,
            Status = reservationDto.Status
        });
        return Ok("Reservation updated");
    }
    
    [HttpDelete("{id:int}")]
    public IActionResult Delete(int id)
    {
        var reservation = Reservations.FirstOrDefault(e => e.Id == id);
        if (reservation == null)
            return NotFound("Reservation not found");
        Reservations.Remove(reservation);
        return NoContent();
    }
}

using System.Collections;
using Microsoft.AspNetCore.Mvc;
using WebApplication1.DTOs;
using WebApplication1.Models;

namespace WebApplication1.Controllers;

[ApiController]
[Route("api/[controller]")]
public class RoomsController:ControllerBase
{
    public static List<Room> Rooms =
    [
        new Room
        {
            Id = 1,
            Name = "Muzyczna",
            BuildingCode = "2a",
            Capacity = 67,
            Floor = 2,
            HasProjector = true,
            IsActive = true,
        },new Room
        {
            Id = 2,
            Name = "Konferencyjna",
            BuildingCode = "2a",
            Capacity = 31,
            Floor = 2,
            HasProjector = false,
            IsActive = true,
        },new Room
        {
            Id = 3,
            Name = "Relaksu",
            BuildingCode = "4b",
            Capacity = 41,
            Floor = 0,
            HasProjector = true,
            IsActive = false,
        },new Room
        {
            Id = 4,
            Name = "Kawiarnia",
            BuildingCode = "c4",
            Capacity = 2,
            Floor = 5,
            HasProjector = false,
            IsActive = false,
        }

    ];

    public static bool ExistsRoom(int id)
    {
        return Rooms.Any(e => e.Id == id);
    }

    public static bool IsActiveRoom(int id)
    {
        return Rooms.Any(e => e.Id == id && e.IsActive);
    }

    [HttpGet("{id:int}")]
    public IActionResult GetById(int id)
    {
        var room = Rooms.FirstOrDefault(e => e.Id == id);
        if (room == null)
            return NotFound();
        return Ok(new RoomDto
        {
            Id = room.Id, Name = room.Name, BuildingCode = room.BuildingCode,Capacity = room.Capacity,
            Floor = room.Floor, HasProjector = room.HasProjector,IsActive = room.IsActive
        });
    }

    [HttpGet("building/{buildingCode}")]
    public IActionResult GetByBuildingCode(string buildingCode)
    {
        var rooms = Rooms.Where(e => e.BuildingCode.Equals(buildingCode)).ToList();
        if (!rooms.Any())
        {
            return NotFound();
        }

        var result = new ArrayList();
        foreach (var room in rooms)
        {
            result.Add(new RoomDto
            {
                Id = room.Id, Name = room.Name, BuildingCode = room.BuildingCode,Capacity = room.Capacity,
                Floor = room.Floor, HasProjector = room.HasProjector,IsActive = room.IsActive
            });
        }
        return Ok(result);
    }

    [HttpGet]
    public IActionResult GetByQuery(
        [FromQuery] string? name,
        [FromQuery] string? buildingCode,
        [FromQuery] int? floor,
        [FromQuery] int? capacity,
        [FromQuery] bool? hasProjector,
        [FromQuery] bool? isActive)
    {
        var result = Rooms
            .Where(r =>
                (string.IsNullOrEmpty(name) || r.Name.ToLower().Contains(name.ToLower())) &&
                (string.IsNullOrEmpty(buildingCode) || r.BuildingCode.ToLower() == buildingCode.ToLower()) &&
                (!floor.HasValue || r.Floor == floor.Value) &&
                (!capacity.HasValue || r.Capacity >= capacity.Value) &&
                (!hasProjector.HasValue || r.HasProjector == hasProjector.Value) &&
                (!isActive.HasValue || r.IsActive == isActive.Value)
            )
            .Select(r => new RoomDto
            {
                Id = r.Id,
                Name = r.Name,
                BuildingCode = r.BuildingCode,
                Floor = r.Floor,
                Capacity = r.Capacity,
                HasProjector = r.HasProjector,
                IsActive = r.IsActive
            })
            .ToList();

        return Ok(result);
    }

    [HttpPost]
    public IActionResult Create([FromBody] CreateRoomDto roomDto)
    {
        var room = new Room
        {
            Id = roomDto.Id, Name = roomDto.Name, BuildingCode = roomDto.BuildingCode, Capacity = roomDto.Capacity,
            Floor = roomDto.Floor,
            HasProjector = roomDto.HasProjector, IsActive = roomDto.IsActive,
        };
        Rooms.Add(room);
        return Created();
    }

    [HttpPut]
    public IActionResult Update( [FromBody] UpdateRoomDto roomDto)
    {
        var room = Rooms.FirstOrDefault(e => e.Id == roomDto.Id);
        if (room == null)
            return NotFound("Room not found");
        Rooms.Remove(room);
        Rooms.Add(new Room
        {
            Id = roomDto.Id, Name = roomDto.Name, BuildingCode = roomDto.BuildingCode, Capacity = roomDto.Capacity,
            Floor = roomDto.Floor,
            HasProjector = roomDto.HasProjector, IsActive = roomDto.IsActive,
        });
        return Ok("room updated");
    }

    [HttpDelete("{id:int}")]
    public IActionResult Delete(int id)
    {
        var room = Rooms.FirstOrDefault(e => e.Id == id);
        if (room == null)
        {
            return NotFound("Room not found");
        }
        Rooms.Remove(room);
        return NoContent();
    }
    
}
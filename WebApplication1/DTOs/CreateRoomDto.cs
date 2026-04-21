using System.ComponentModel.DataAnnotations;

namespace WebApplication1.DTOs;

public class CreateRoomDto
{
    
    public int Id { get; set; }
    [MaxLength(25), Required]
    public string Name { get; set; } 
    [MaxLength(25), Required]
    public string BuildingCode { get; set; }
    public int Floor  { get; set; }
    [Range(1, int.MaxValue)]
    public int Capacity { get; set; }
    public bool HasProjector { get; set; }
    public bool IsActive { get; set; }
}
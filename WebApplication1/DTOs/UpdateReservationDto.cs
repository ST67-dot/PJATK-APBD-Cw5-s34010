using System.ComponentModel.DataAnnotations;
using WebApplication1.Enums;

namespace WebApplication1.DTOs;

public class UpdateReservationDto: IValidatableObject
{
    public int Id { get; set; }
    public int RoomId { get; set; }
    [MaxLength(25), Required]
    public string OrganizerName { get; set; }
    [MaxLength(25), Required]
    public string Topic { get; set; } 
    public DateTime Date { get; set; }
    public DateTime StartTime { get; set; }
    public DateTime EndTime { get; set; }
    public Status Status { get; set; }
    
    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (EndTime <= StartTime)
        {
            yield return new ValidationResult("EndTime must be greater than StartTime"
                , new[] { nameof(EndTime) });
        }
    }
}
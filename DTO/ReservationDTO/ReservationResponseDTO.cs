using PruebaCSharp.Models;

namespace PruebaCSharp.DTO.ReservationDTO;

public class ReservationResponseDTO
{
    public int Id { get; set; }
    public DateOnly Date { get; set; } 
    public StateEnum State { get; set; } 
    public TimeOnly StartTime { get; set; }
    public TimeOnly EndTime { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.Now;
    
    //navegacion
    public int UserId { get; set; }
    public string UserName { get; set; } = string.Empty;
    
    public int SpaceId { get; set; }
    public string SpaceName { get; set; } = string.Empty;
    
} 

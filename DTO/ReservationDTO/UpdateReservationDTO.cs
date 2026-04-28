using System.ComponentModel.DataAnnotations;
using PruebaCSharp.Models;

namespace PruebaCSharp.DTO.ReservationDTO;

public class UpdateReservationDTO
{
    public int Id { get; set; } 
    [Required(ErrorMessage = "La fecha es obligatoria")]
    public DateOnly Date { get; set; } 

    [Required(ErrorMessage = "La hora de inicio es obligatoria")]
    public TimeOnly StartTime { get; set; } 

    [Required(ErrorMessage = "La hora de fin es obligatoria")]
    public TimeOnly EndTime { get; set; } 
    
    [Required(ErrorMessage = "El estado es requerido")]
    public StateEnum State { get; set; }

    [Required(ErrorMessage = "El usuario es obligatorio")]
    public int UserId { get; set; }

    [Required(ErrorMessage = "El espacio es obligatorio")]
    public int SpaceId { get; set; }
}

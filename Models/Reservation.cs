using System.ComponentModel.DataAnnotations;

namespace PruebaCSharp.Models;

public enum StateEnum {
    Activa,
    Cancelada,
    Finalizada
}

public class Reservation
{
    [Key]
    public int Id { get; set; }

    [MaxLength(50)]
    public DateOnly Date { get; set; } 
    
    [Required]
    public StateEnum State { get; set; } = StateEnum.Activa;
    
    [Required] [MaxLength(100)] 
    public TimeOnly StartTime { get; set; }
  
    [Required] [MaxLength(150)] 
    public TimeOnly EndTime { get; set; }
    
    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public DateTime UpdatedAt { get; set; } = DateTime.Now;
  
    public DateTime? DeletedAt { get; set; }
    
    //User
    public int UserId { get; set; }
    public User User { get; set; } = null!;
    
    //Space
    public int SpaceId { get; set; }
    public Space Space { get; set; } = null!;
}


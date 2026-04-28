using System.ComponentModel.DataAnnotations;

namespace PruebaCSharp.Models;

public enum TypeSpaceEnum
{
    Fútbol,
    Baloncesto,
    Piscina
}

public class Space
{
    [Key]
    public int Id { get; set; }
    
    [Required] [MaxLength(100)] 
    public string Name { get; set; } = string.Empty;
  
    [Required] [MaxLength(150)] //enum en la view
    public TypeSpaceEnum TypeSpace { get; set; }
  
    [Required] 
    public int Capacity { get; set; } 
    
    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public DateTime UpdatedAt { get; set; } = DateTime.Now;
    public DateTime? DeletedAt { get; set; }
    
    public ICollection<Reservation> Reservations { get; set; }   = new List<Reservation>();
}

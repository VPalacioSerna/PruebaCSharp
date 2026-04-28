using System.ComponentModel.DataAnnotations;
using System.Text.Json;

namespace PruebaCSharp.Models;

public class User
{
    [Key]
    public int Id { get; set; }

    [MaxLength(50)]
    public string Document { get; set; } = string.Empty;
    
    [Required] [MaxLength(100)] 
    public string Name { get; set; } = string.Empty;
  
    [Required] [MaxLength(150)] [EmailAddress]
    public string Email { get; set; } = string.Empty;
  
    [MaxLength(15)]
    public string Phone { get; set; } = string.Empty;
  
    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public DateTime UpdatedAt { get; set; } = DateTime.Now;
    public DateTime? DeletedAt { get; set; }
    
    public ICollection<Reservation> Reservations { get; set; }   = new List<Reservation>();
}
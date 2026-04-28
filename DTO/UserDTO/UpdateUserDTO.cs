using System.ComponentModel.DataAnnotations;

namespace PruebaCSharp.DTO.UserDTO;

public class UpdateUserDTO
{
    public int Id { get; set; } 

    [MaxLength(100)]
    public string Document { get; set; } = string.Empty;
    
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    [EmailAddress(ErrorMessage = "Email invalid")]
    [MaxLength(150)]
    public string Email { get; set; } = string.Empty;
  
    [MaxLength(15)]
    public string Phone { get; set; } = string.Empty;
}
using System.ComponentModel.DataAnnotations;

namespace PruebaCSharp.DTO.UserDTO;

public class CreateUserDTO
{
    [Required(ErrorMessage = "The document is required")]
    [MaxLength(50, ErrorMessage = "Maximum 50 characters")]
    public string Document { get; set; } = string.Empty;
    
    [Required(ErrorMessage = "The name is required")]
    [MaxLength(100, ErrorMessage = "Maximum 100 characters")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "The email is required")]
    [EmailAddress(ErrorMessage = "Email invalid")]
    [MaxLength(150)]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "The phone is required")]
    [MaxLength(15, ErrorMessage = "Maximum 15 characters")]
    public string Phone { get; set; } = string.Empty;
}
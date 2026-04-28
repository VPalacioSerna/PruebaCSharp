using System.ComponentModel.DataAnnotations;
using PruebaCSharp.Models;

namespace PruebaCSharp.DTO.SpaceDTO;

public class UpdateSpaceDTO
{
    public int Id { get; set; }
    
    [Required(ErrorMessage = "The name is required")]
    [MaxLength(100, ErrorMessage = "Maximum 100 characters")]
    public string Name { get; set; } = string.Empty;
    
    [Required(ErrorMessage = "The Type space is required")]
    public TypeSpaceEnum TypeSpace { get; set; } 
    
    [Required(ErrorMessage = "The capacity is required")]
    public int Capacity { get; set; } 
}
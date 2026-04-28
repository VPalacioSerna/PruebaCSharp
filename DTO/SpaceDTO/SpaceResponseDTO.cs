using PruebaCSharp.Models;

namespace PruebaCSharp.DTO.SpaceDTO;

public class SpaceResponseDTO
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public TypeSpaceEnum TypeSpace { get; set; } 
    
    public int Capacity { get; set; } 
    
    public DateTime CreatedAt { get; set; }
}
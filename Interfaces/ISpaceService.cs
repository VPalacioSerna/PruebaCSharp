using PruebaCSharp.DTO.SpaceDTO;
using PruebaCSharp.Response;

namespace PruebaCSharp.Interfaces;

public interface ISpaceService
{
    Task<ServiceResponse<IEnumerable<SpaceResponseDTO>>> GetAll();
    Task<ServiceResponse<SpaceResponseDTO>> GetById(int id);
    Task<ServiceResponse<SpaceResponseDTO>> Create(CreateSpaceDTO dto);
    Task<ServiceResponse<SpaceResponseDTO>> Update(UpdateSpaceDTO dto);
    Task<ServiceResponse<SpaceResponseDTO>> Delete(int id);
}
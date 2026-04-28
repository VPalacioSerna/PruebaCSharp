using PruebaCSharp.DTO.UserDTO;
using PruebaCSharp.Response;

namespace PruebaCSharp.Interfaces;

public interface IUserService
{
    Task<ServiceResponse<IEnumerable<UserResponseDTO>>> GetAll();
    Task<ServiceResponse<UserResponseDTO>> GetById(int id);
    Task<ServiceResponse<UserResponseDTO>> Create(CreateUserDTO user);
    Task<ServiceResponse<UserResponseDTO>> Update(UpdateUserDTO user);
    Task<ServiceResponse<UserResponseDTO>> Delete(int id);
}
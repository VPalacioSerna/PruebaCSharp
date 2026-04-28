using PruebaCSharp.DTO.ReservationDTO;
using PruebaCSharp.Response;

namespace PruebaCSharp.Interfaces;

public interface IReservationService
{
    Task<ServiceResponse<IEnumerable<ReservationResponseDTO>>> GetAll();
    Task<ServiceResponse<ReservationResponseDTO>> GetById(int id);
    Task<ServiceResponse<ReservationResponseDTO>> Create(CreateReservationDTO dto);
    Task<ServiceResponse<ReservationResponseDTO>> Update(UpdateReservationDTO dto);
    Task<ServiceResponse<ReservationResponseDTO>> Delete(int id);
    
}
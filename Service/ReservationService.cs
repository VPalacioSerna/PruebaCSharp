using Microsoft.EntityFrameworkCore;
using PruebaCSharp.Data;
using PruebaCSharp.DTO.ReservationDTO;
using PruebaCSharp.Interfaces;
using PruebaCSharp.Models;
using PruebaCSharp.Response;

namespace PruebaCSharp.Service;

public class ReservationService : IReservationService
{
    private readonly AppDbContext _context;
    
    public ReservationService(AppDbContext context)
    {
        _context = context;
    }
    
    public async Task<ServiceResponse<IEnumerable<ReservationResponseDTO>>> GetAll()
    {
        try
        {
            var reservations = await _context.Reservations
                .Where(r => r.DeletedAt == null)
                .Include(r => r.User)
                .Include(r => r.Space)
                .Select(r => new ReservationResponseDTO
                {
                    Id = r.Id,
                    Date = r.Date,
                    State =  r.State,
                    StartTime =  r.StartTime,
                    EndTime =  r.EndTime,
                    UserId = r.UserId,
                    UserName = r.User.Name,
                    SpaceId =  r.SpaceId,
                    SpaceName = r.Space.Name,
                    CreatedAt = r.CreatedAt
                })
                .ToListAsync();

            return ServiceResponse<IEnumerable<ReservationResponseDTO>>.Ok(reservations);
        }
        catch (Exception e)
        {
            return ServiceResponse<IEnumerable<ReservationResponseDTO>>.Error(null, e.Message);
        }
    }

    public async Task<ServiceResponse<ReservationResponseDTO>> GetById(int id)
    {
        try
        {
            var reservation = await _context.Reservations
                .Where(r => r.Id == id && r.DeletedAt == null)
                .Include(r => r.User)
                .Include(r => r.Space)
                .Select(r => new ReservationResponseDTO
                {
                    Id = r.Id,
                    Date = r.Date,
                    State =  r.State,
                    StartTime =  r.StartTime,
                    EndTime =  r.EndTime,
                    UserId = r.UserId,
                    UserName = r.User.Name,
                    SpaceId =  r.SpaceId,
                    SpaceName = r.Space.Name,
                    CreatedAt = r.CreatedAt
                })
                .FirstOrDefaultAsync();
            if (reservation == null)
                return ServiceResponse<ReservationResponseDTO>.Error(null, "Reservation not found");
            
            return ServiceResponse<ReservationResponseDTO>.Ok(reservation, "Reservation found");
        }
        catch (Exception e)
        {
            return ServiceResponse<ReservationResponseDTO>.Error(null, e.Message);
        }
    }

    public async Task<ServiceResponse<ReservationResponseDTO>> Create(CreateReservationDTO dto)
    {
        try
        {
            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.Id == dto.UserId && u.DeletedAt == null);
            if (user == null)
                return ServiceResponse<ReservationResponseDTO>.Error(null, "User not found");

            if (dto.Date < DateOnly.FromDateTime(DateTime.Today))
            {
                return ServiceResponse<ReservationResponseDTO>.Error(
                    null,
                    "La fecha debe ser despues de hoy"
                );
            }
            
            var space = await _context.Spaces
                .FirstOrDefaultAsync(s => s.Id == dto.SpaceId && s.DeletedAt == null);
            if (space == null)
                return ServiceResponse<ReservationResponseDTO>.Error(null, "Space not found");
            
            if (dto.EndTime <= dto.StartTime)
                return ServiceResponse<ReservationResponseDTO>
                    .Error(null, "La hora de inicio debe ser mayor a la de fin");

            //validar solapamiento
            
            
            var reservation = new Reservation
            {   
                UserId = dto.UserId,
                SpaceId = dto.SpaceId,
                Date = dto.Date,
                StartTime = dto.StartTime,
                EndTime = dto.EndTime,
                State = StateEnum.Activa,
                CreatedAt = DateTime.Now,
                UpdatedAt = DateTime.Now
            };
            
            await _context.Reservations.AddAsync(reservation);
            await _context.SaveChangesAsync();
            
            return ServiceResponse<ReservationResponseDTO>.Ok(new ReservationResponseDTO
            {
                Id = reservation.Id,
                Date = reservation.Date,
                State = reservation.State,
                StartTime =  reservation.StartTime,
                EndTime =  reservation.EndTime, 
                UserId = reservation.UserId,
                UserName = reservation.User.Name,
                SpaceId =  reservation.SpaceId,
                SpaceName = reservation.Space.Name,
                CreatedAt = reservation.CreatedAt
            }, "Reservation created");
            
        }
        catch (Exception e)
        {
            return ServiceResponse<ReservationResponseDTO>.Error(null, e.Message);
        }
    }

    public async Task<ServiceResponse<ReservationResponseDTO>> Update(UpdateReservationDTO dto)
    {
        try
        {
            var reservation = await _context.Reservations
                .Include(r => r.User)
                .Include(r => r.Space)
                .FirstOrDefaultAsync(r => r.Id == dto.Id  && r.DeletedAt == null);
            
            if (reservation == null)
                return ServiceResponse<ReservationResponseDTO>.Error(null, "Reservation not found");

            if (reservation.State == StateEnum.Cancelada || reservation.State == StateEnum.Finalizada)
                return ServiceResponse<ReservationResponseDTO>.Error(null,
                    "No se puede modificar un estado en cancelado o finalizado");
            
            if (dto.EndTime <= dto.StartTime)
                return ServiceResponse<ReservationResponseDTO>.Error(null, "La hora de inicio debe ser mayor a la de fin");
            
            //validar solapamiento
            
            reservation.Date = dto.Date;
            reservation.StartTime = dto.StartTime;
            reservation.EndTime = dto.EndTime;
            reservation.State = dto.State;
            reservation.UserId = dto.UserId;
            reservation.SpaceId = dto.SpaceId;
            reservation.UpdatedAt = DateTime.Now;
            
            await _context.SaveChangesAsync();
            
            return ServiceResponse<ReservationResponseDTO>.Ok(new ReservationResponseDTO
            {
                Id = reservation.Id,
                Date = reservation.Date,
                State = reservation.State,
                StartTime =  reservation.StartTime,
                EndTime =  reservation.EndTime, 
                UserId = reservation.UserId,
                UserName = reservation.User.Name,
                SpaceId =  reservation.SpaceId,
                SpaceName = reservation.Space.Name,
                CreatedAt = reservation.CreatedAt
            }, "Reservation updated");
        }
        catch (Exception e)
        {
            return ServiceResponse<ReservationResponseDTO>.Error(null, e.Message);
        }
    }

    public async Task<ServiceResponse<ReservationResponseDTO>> Delete(int id)
    {
        try
        {
            var reservation = await _context.Reservations
                .FirstOrDefaultAsync(r => r.Id == id && r.DeletedAt == null);
            
            if (reservation == null)
                return ServiceResponse<ReservationResponseDTO>.Error(null, "Reservation not found");

            if (reservation.State != StateEnum.Activa)
                return ServiceResponse<ReservationResponseDTO>.Error(null,
                    "Solo se pueden eliminar las reservas activas");

            reservation.DeletedAt = DateTime.Now;
            reservation.UpdatedAt = DateTime.Now;
            
            await _context.SaveChangesAsync();
            
            return ServiceResponse<ReservationResponseDTO>.Ok(new ReservationResponseDTO
            {
                Id = reservation.Id,
                Date = reservation.Date,
                State = reservation.State,
                StartTime =  reservation.StartTime,
                EndTime =  reservation.EndTime, 
                UserId = reservation.UserId,
                UserName = reservation.User.Name,
                SpaceId =  reservation.SpaceId,
                SpaceName = reservation.Space.Name,
                CreatedAt = reservation.CreatedAt
            }, "Reservation deleted");
        }
        catch (Exception e)
        {
            return ServiceResponse<ReservationResponseDTO>.Error(null, e.Message);
        }
    }
    
}

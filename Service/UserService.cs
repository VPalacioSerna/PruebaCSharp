using Microsoft.EntityFrameworkCore;
using PruebaCSharp.Data;
using PruebaCSharp.DTO.UserDTO;
using PruebaCSharp.Interfaces;
using PruebaCSharp.Models;
using PruebaCSharp.Response;

namespace PruebaCSharp.Service;

public class UserService : IUserService
{
    private readonly AppDbContext _context;
    
    public UserService(AppDbContext context)
    {
        _context = context;
    }
    
    public async Task<ServiceResponse<IEnumerable<UserResponseDTO>>> GetAll()
    {
        try
        {
            var users = await _context.Users
                .Where(u => u.DeletedAt == null) //no trae los eliminados
                .Select(u => new UserResponseDTO //mapea(trae) desde user para enviar
                {
                    Id =  u.Id,
                    Document =  u.Document,
                    Name = u.Name,
                    Email = u.Email,
                    Phone = u.Phone,
                    CreatedAt = u.CreatedAt
                })
                .ToListAsync();
      
            return ServiceResponse<IEnumerable<UserResponseDTO>>.Ok(users);
        }
        catch (Exception e)
        {
            return ServiceResponse<IEnumerable<UserResponseDTO>>.Error(null, e.Message);
        }
    }
    
    public async Task<ServiceResponse<UserResponseDTO>> GetById(int id)
    {
        try
        {
            var user = await _context.Users
                .Where(u => u.Id == id && u.DeletedAt == null) //filtra id y eliminados
                .Select(u => new UserResponseDTO
                {
                    Id = u.Id,
                    Document =   u.Document,
                    Name =  u.Name,
                    Email = u.Email,
                    Phone = u.Phone,
                    CreatedAt = u.CreatedAt
                })
                .FirstOrDefaultAsync();
            return ServiceResponse<UserResponseDTO>.Ok(user,  "User found");
        }
        catch (Exception e)
        {
            return ServiceResponse<UserResponseDTO>.Error(null, e.Message);
        }
    }
    
    public async Task<ServiceResponse<UserResponseDTO>> Create(CreateUserDTO dto)
    {
        try
        {
            var exist = await _context.Users
                .AnyAsync(u => u.Email == dto.Email || u.Document == dto.Document); //valida email y documento repetido
            if (exist)
                return ServiceResponse<UserResponseDTO>.Error(null, "This email address or document already exists");

            var user = new User //trae de la vista y crea el nuevo
            {
                Document = dto.Document,
                Name = dto.Name,
                Email = dto.Email,
                Phone = dto.Phone,
                CreatedAt = DateTime.Now,
                UpdatedAt = DateTime.Now
            };
      
            await _context.Users.AddAsync(user); 
            await _context.SaveChangesAsync();
      
            return ServiceResponse<UserResponseDTO>.Ok(new UserResponseDTO //devuelve data (la vista)
            {
                Id =  user.Id,
                Document = user.Document,
                Name = user.Name,
                Email = user.Email,
                Phone = user.Phone,
                CreatedAt = user.CreatedAt
            }, "User created"); 
        }
        catch (Exception e)
        {
            return ServiceResponse<UserResponseDTO>.Error(null, e.Message);
        }
    }
    
    public async Task<ServiceResponse<UserResponseDTO>> Update(UpdateUserDTO dto)
    {
        try
        {
            var existing = await _context.Users 
                .FirstOrDefaultAsync(u => u.Id == dto.Id && u.DeletedAt == null);
            if (existing == null)
                return ServiceResponse<UserResponseDTO>.Error(null, "User not found");
      
            //actualiza datos
            existing.Document = dto.Document;
            existing.Name = dto.Name;
            existing.Email = dto.Email;
            existing.Phone = dto.Phone;
            existing.UpdatedAt = DateTime.Now;
      
            await _context.SaveChangesAsync();
      
            //retorna vista al user (dto)
            return ServiceResponse<UserResponseDTO>.Ok(new UserResponseDTO
            {
                Id =   existing.Id,
                Document = existing.Document,
                Name =   existing.Name,
                Email = existing.Email,
                Phone = existing.Phone,
                CreatedAt = existing.CreatedAt
            },"User updated");
        }
        catch (Exception e)
        {
            return ServiceResponse<UserResponseDTO>.Error(null, e.Message);
        }
    }
    
    public async Task<ServiceResponse<UserResponseDTO>> Delete(int id)
    {
        try
        {
            var user = await _context.Users 
                .FirstOrDefaultAsync(u => u.Id == id);
            if (user == null)
                return ServiceResponse<UserResponseDTO>.Error(null, "User not found");
      
            user.UpdatedAt = DateTime.Now;
            user.DeletedAt = DateTime.Now; //actualiza variable
      
            await _context.SaveChangesAsync();
      
            return ServiceResponse<UserResponseDTO>.Ok(new UserResponseDTO
            {
                Id =   user.Id,
                Document = user.Document,   
                Name = user.Name,
                Email = user.Email,
                Phone = user.Phone,
                CreatedAt = user.CreatedAt
            },  "User deleted");
        }
        catch (Exception e)
        {
            return ServiceResponse<UserResponseDTO>.Error(null, e.Message);
        }
    }
}
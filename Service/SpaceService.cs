using Microsoft.EntityFrameworkCore;
using PruebaCSharp.Data;
using PruebaCSharp.DTO.SpaceDTO;
using PruebaCSharp.Interfaces;
using PruebaCSharp.Models;
using PruebaCSharp.Response;

namespace PruebaCSharp.Service;

public class SpaceService : ISpaceService
{
    private readonly AppDbContext _context;

    public SpaceService(AppDbContext context)
    {
        _context = context;
    }
    
    public async Task<ServiceResponse<IEnumerable<SpaceResponseDTO>>> GetAll()
    {
        try
        {
            var spaces = await _context.Spaces
                .Where(s => s.DeletedAt == null) //no trae los eliminados
                .Select(s => new SpaceResponseDTO //mapea(trae) desde user para enviar
                {
                    Id =  s.Id,
                    Name =  s.Name,
                    TypeSpace = s.TypeSpace,
                    Capacity = s.Capacity,
                    CreatedAt = s.CreatedAt
                })
                .ToListAsync();
      
            return ServiceResponse<IEnumerable<SpaceResponseDTO>>.Ok(spaces);
        }
        catch (Exception e)
        {
            return ServiceResponse<IEnumerable<SpaceResponseDTO>>.Error(null, e.Message);
        }
    }

    public async Task<ServiceResponse<SpaceResponseDTO>> GetById(int id)
    {
        try
        {
            var space = await _context.Spaces
                .Where(s => s.Id == id && s.DeletedAt == null)
                .Select(s => new SpaceResponseDTO
                {
                    Id = s.Id,
                    Name = s.Name,
                    TypeSpace = s.TypeSpace,
                    Capacity = s.Capacity,
                    CreatedAt = s.CreatedAt
                }).FirstOrDefaultAsync();
            return ServiceResponse<SpaceResponseDTO>.Ok(space, "Space found");
        }
        catch (Exception e)
        {
            return ServiceResponse<SpaceResponseDTO>.Error(null, e.Message);
        }
    }

    public async Task<ServiceResponse<SpaceResponseDTO>> Create(CreateSpaceDTO dto)
    {
        try
        {
            var exists = await _context.Spaces
                .AnyAsync(s => s.Name == dto.Name);
            if (exists)
                return ServiceResponse<SpaceResponseDTO>.Error(null, "Space with same name already exists");

            var space = new Space
            {
                Name = dto.Name,
                TypeSpace = dto.TypeSpace,
                Capacity = dto.Capacity,
                CreatedAt = DateTime.Now,
                UpdatedAt = DateTime.Now
            };
            
            await _context.Spaces.AddAsync(space);
            await _context.SaveChangesAsync();
            
            return ServiceResponse<SpaceResponseDTO>.Ok(new SpaceResponseDTO
            {
                Id = space.Id,
                Name = space.Name,
                TypeSpace = space.TypeSpace,
                Capacity = space.Capacity,  
                CreatedAt = space.CreatedAt
            }, "Space created");
        }
        catch (Exception e)
        {
            return ServiceResponse<SpaceResponseDTO>.Error(null, e.Message);
        }
    }

    public async Task<ServiceResponse<SpaceResponseDTO>> Update(UpdateSpaceDTO dto)
    {
        try
        {
            var existing = await _context.Spaces
                .FirstOrDefaultAsync(s => s.Id == dto.Id && s.DeletedAt == null);
            if (existing == null)
                return ServiceResponse<SpaceResponseDTO>.Error(null, "Space not found");
            
            existing.Name = dto.Name;
            existing.TypeSpace = dto.TypeSpace;
            existing.Capacity = dto.Capacity;
            existing.UpdatedAt = DateTime.Now;  
            
            await _context.SaveChangesAsync();
            
            return ServiceResponse<SpaceResponseDTO>.Ok(new SpaceResponseDTO
            {
                Id = existing.Id,
                Name = existing.Name,
                TypeSpace = existing.TypeSpace,
                Capacity = existing.Capacity,
                CreatedAt = existing.CreatedAt
            }, "Space updated");
        }
        catch (Exception e)
        {
            return ServiceResponse<SpaceResponseDTO>.Error(null, e.Message);
        }
    }

    public async Task<ServiceResponse<SpaceResponseDTO>> Delete(int id)
    {
        try
        {
            var space = await _context.Spaces
                .FirstOrDefaultAsync(s => s.Id == id);
            if (space == null)
                return ServiceResponse<SpaceResponseDTO>.Error(null, "Space not found");

            space.UpdatedAt = DateTime.Now;
            space.DeletedAt = DateTime.Now;

            await _context.SaveChangesAsync();

            return ServiceResponse<SpaceResponseDTO>.Ok(new SpaceResponseDTO
            {
                Id = space.Id,
                Name = space.Name,
                TypeSpace = space.TypeSpace,
                Capacity = space.Capacity,
                CreatedAt = space.CreatedAt
            }, "Space deleted");
        }
        catch (Exception e)
        {
            return ServiceResponse<SpaceResponseDTO>.Error(null, e.Message);
        }
    }
    
}
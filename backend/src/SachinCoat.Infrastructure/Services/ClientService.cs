using Microsoft.EntityFrameworkCore;
using SachinCoat.Application.DTOs;
using SachinCoat.Application.Interfaces;
using SachinCoat.Domain.Entities;
using SachinCoat.Infrastructure.Persistence.Seeder;

namespace SachinCoat.Infrastructure.Services;

public class ClientService : IClientService
{
    private readonly SachinCoatDbContext _context;

    public ClientService(SachinCoatDbContext context)
    {
        _context = context;
    }

    // GET ALL ACTIVE, NON-DELETED CLIENTS
    public async Task<IEnumerable<ClientResponseDto>> GetAllAsync()
    {
        return await _context.Clients
            .AsNoTracking()
            .Where(x => !x.IsDeleted)
            .OrderByDescending(x => x.CreatedAt)
            .Select(x => MapToDto(x))
            .ToListAsync();
    }

    // GET BY ID
    public async Task<ClientResponseDto?> GetByIdAsync(int id)
    {
        var client = await _context.Clients
            .AsNoTracking()
            .FirstOrDefaultAsync(x =>
                x.ClientId == id &&
                !x.IsDeleted);

        return client == null ? null : MapToDto(client);
    }

    // CREATE
    public async Task<ClientResponseDto?> CreateAsync(ClientCreateDto dto)
    {
        // Validate LocationId if supplied
        if (dto.LocationId.HasValue)
        {
            var locationExists = await _context.Locations
                .AnyAsync(x => x.LocationId == dto.LocationId.Value);

            if (!locationExists)
                return null;
        }

        var client = new Client
        {
            FullName = dto.FullName.Trim(),
            Phone = dto.Phone.Trim(),
            Email = dto.Email?.Trim(),
            LocationId = dto.LocationId,
            Notes = dto.Notes?.Trim(),
            IsActive = dto.IsActive,
            IsDeleted = false,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = null
        };

        _context.Clients.Add(client);

        await _context.SaveChangesAsync();

        return MapToDto(client);
    }

    // UPDATE
    public async Task<ClientResponseDto?> UpdateAsync(int id, ClientUpdateDto dto)
    {
        var client = await _context.Clients
            .FirstOrDefaultAsync(x =>
                x.ClientId == id &&
                !x.IsDeleted);

        if (client == null)
            return null;

        // Validate LocationId if supplied
        if (dto.LocationId.HasValue)
        {
            var locationExists = await _context.Locations
                .AnyAsync(x => x.LocationId == dto.LocationId.Value);

            if (!locationExists)
                return null;
        }

        client.FullName = dto.FullName.Trim();
        client.Phone = dto.Phone.Trim();
        client.Email = dto.Email?.Trim();
        client.LocationId = dto.LocationId;
        client.Notes = dto.Notes?.Trim();
        client.IsActive = dto.IsActive;
        client.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        return MapToDto(client);
    }

    // SOFT DELETE
    public async Task<bool> DeleteAsync(int id)
    {
        var client = await _context.Clients
            .FirstOrDefaultAsync(x =>
                x.ClientId == id &&
                !x.IsDeleted);

        if (client == null)
            return false;

        client.IsDeleted = true;
        client.IsActive = false;
        client.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        return true;
    }

    // MAPPING
    private static ClientResponseDto MapToDto(Client client)
    {
        return new ClientResponseDto
        {
            ClientId = client.ClientId,
            FullName = client.FullName,
            Phone = client.Phone,
            Email = client.Email,
            LocationId = client.LocationId,
            Notes = client.Notes,
            IsActive = client.IsActive,
            IsDeleted = client.IsDeleted,
            CreatedAt = client.CreatedAt,
            UpdatedAt = client.UpdatedAt
        };
    }
}
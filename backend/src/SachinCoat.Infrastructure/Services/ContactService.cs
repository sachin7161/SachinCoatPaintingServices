using Microsoft.EntityFrameworkCore;
using SachinCoat.Application.DTOs;
using SachinCoat.Application.Interfaces;
using SachinCoat.Domain.Entities;
using SachinCoat.Infrastructure.Persistence.Seeder;

namespace SachinCoat.Infrastructure.Services;

public class ContactService : IContactService
{
    private readonly SachinCoatDbContext _context;

    private static readonly string[] AllowedStatuses =
    {
        "New",
        "Read",
        "Replied",
        "Closed"
    };

    public ContactService(SachinCoatDbContext context)
    {
        _context = context;
    }

    // GET ALL
    public async Task<IEnumerable<ContactResponseDto>> GetAllAsync()
    {
        return await _context.Contacts
            .AsNoTracking()
            .Where(x => !x.IsDeleted)
            .OrderByDescending(x => x.CreatedAt)
            .Select(x => MapToDto(x))
            .ToListAsync();
    }

    // GET BY ID
    public async Task<ContactResponseDto?> GetByIdAsync(int id)
    {
        var contact = await _context.Contacts
            .AsNoTracking()
            .FirstOrDefaultAsync(x =>
                x.ContactId == id &&
                !x.IsDeleted);

        return contact == null ? null : MapToDto(contact);
    }

    // CREATE
    public async Task<ContactResponseDto?> CreateAsync(ContactCreateDto dto)
    {
        var contact = new Contact
        {
            Name = dto.Name.Trim(),
            Phone = dto.Phone?.Trim(),
            Email = dto.Email?.Trim(),
            Subject = dto.Subject?.Trim(),
            Message = dto.Message.Trim(),
            Status = "New",
            IsDeleted = false,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = null
        };

        _context.Contacts.Add(contact);

        await _context.SaveChangesAsync();

        return MapToDto(contact);
    }

    // UPDATE
    public async Task<ContactResponseDto?> UpdateAsync(int id, ContactUpdateDto dto)
    {
        var contact = await _context.Contacts
            .FirstOrDefaultAsync(x =>
                x.ContactId == id &&
                !x.IsDeleted);

        if (contact == null)
            return null;

        var status = dto.Status.Trim();

        if (!AllowedStatuses.Any(x =>
                x.Equals(status, StringComparison.OrdinalIgnoreCase)))
        {
            throw new ArgumentException(
                "Invalid status. Allowed values: New, Read, Replied, Closed.");
        }

        // Normalize status
        status = AllowedStatuses.First(x =>
            x.Equals(status, StringComparison.OrdinalIgnoreCase));

        contact.Name = dto.Name.Trim();
        contact.Phone = dto.Phone?.Trim();
        contact.Email = dto.Email?.Trim();
        contact.Subject = dto.Subject?.Trim();
        contact.Message = dto.Message.Trim();
        contact.Status = status;
        contact.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        return MapToDto(contact);
    }

    // SOFT DELETE
    public async Task<bool> DeleteAsync(int id)
    {
        var contact = await _context.Contacts
            .FirstOrDefaultAsync(x =>
                x.ContactId == id &&
                !x.IsDeleted);

        if (contact == null)
            return false;

        contact.IsDeleted = true;
        contact.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        return true;
    }

    // MAPPING
    private static ContactResponseDto MapToDto(Contact contact)
    {
        return new ContactResponseDto
        {
            ContactId = contact.ContactId,
            Name = contact.Name,
            Phone = contact.Phone,
            Email = contact.Email,
            Subject = contact.Subject,
            Message = contact.Message,
            Status = contact.Status,
            IsDeleted = contact.IsDeleted,
            CreatedAt = contact.CreatedAt,
            UpdatedAt = contact.UpdatedAt
        };
    }
}
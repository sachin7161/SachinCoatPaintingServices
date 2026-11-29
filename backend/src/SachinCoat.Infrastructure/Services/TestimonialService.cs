using Microsoft.EntityFrameworkCore;
using SachinCoat.Application.DTOs;
using SachinCoat.Application.Interfaces;
using SachinCoat.Domain.Entities;
using SachinCoat.Infrastructure.Persistence.Seeder;

namespace SachinCoat.Infrastructure.Services;

public class TestimonialService : ITestimonialService
{
    private readonly SachinCoatDbContext _context;

    public TestimonialService(SachinCoatDbContext context)
    {
        _context = context;
    }

    // GET ALL - Admin
    public async Task<IEnumerable<TestimonialResponseDto>> GetAllAsync()
    {
        var testimonials = await _context.Testimonials
            .AsNoTracking()
            .Where(x => !x.IsDeleted)
            .OrderByDescending(x => x.CreatedAt)
            .ToListAsync();

        return testimonials.Select(MapToDto);
    }

    // GET APPROVED - Public Website
    public async Task<IEnumerable<TestimonialResponseDto>> GetApprovedAsync()
    {
        var testimonials = await _context.Testimonials
            .AsNoTracking()
            .Where(x =>
                !x.IsDeleted &&
                x.IsApproved &&
                x.IsActive)
            .OrderByDescending(x => x.IsFeatured)
            .ThenByDescending(x => x.CreatedAt)
            .ToListAsync();

        return testimonials.Select(MapToDto);
    }

    // GET BY ID
    public async Task<TestimonialResponseDto?> GetByIdAsync(int id)
    {
        var testimonial = await _context.Testimonials
            .AsNoTracking()
            .FirstOrDefaultAsync(x =>
                x.TestimonialId == id &&
                !x.IsDeleted);

        return testimonial == null
            ? null
            : MapToDto(testimonial);
    }

    // CREATE
    public async Task<TestimonialResponseDto> CreateAsync(
        TestimonialCreateDto dto)
    {
        var clientName = await GetClientNameAsync(
            dto.ClientId,
            dto.ClientName);

        if (dto.IsFeatured)
        {
            await ResetFeaturedAsync();
        }

        var testimonial = new Testimonial
        {
            ClientId = dto.ClientId,
            ClientName = clientName,
            Rating = dto.Rating,
            Review = dto.Review.Trim(),

            IsApproved = false, // Approval required
            IsFeatured = dto.IsFeatured,
            IsActive = dto.IsActive,
            IsDeleted = false,

            CreatedAt = DateTime.UtcNow
        };

        _context.Testimonials.Add(testimonial);

        await _context.SaveChangesAsync();

        return MapToDto(testimonial);
    }

    // UPDATE
    public async Task<TestimonialResponseDto?> UpdateAsync(
        int id,
        TestimonialUpdateDto dto)
    {
        var testimonial = await _context.Testimonials
            .FirstOrDefaultAsync(x =>
                x.TestimonialId == id &&
                !x.IsDeleted);

        if (testimonial == null)
            return null;

        var clientName = await GetClientNameAsync(
            dto.ClientId,
            dto.ClientName);

        if (dto.IsFeatured)
        {
            await ResetFeaturedAsync(id);
        }

        testimonial.ClientId = dto.ClientId;
        testimonial.ClientName = clientName;
        testimonial.Rating = dto.Rating;
        testimonial.Review = dto.Review.Trim();

        testimonial.IsApproved = dto.IsApproved;
        testimonial.IsFeatured = dto.IsFeatured;
        testimonial.IsActive = dto.IsActive;

        testimonial.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        return MapToDto(testimonial);
    }

    // SOFT DELETE
    public async Task<bool> DeleteAsync(int id)
    {
        var testimonial = await _context.Testimonials
            .FirstOrDefaultAsync(x =>
                x.TestimonialId == id &&
                !x.IsDeleted);

        if (testimonial == null)
            return false;

        testimonial.IsDeleted = true;
        testimonial.IsActive = false;
        testimonial.IsFeatured = false;
        testimonial.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        return true;
    }

    // FETCH CLIENT NAME USING CLIENT ID
    private async Task<string> GetClientNameAsync(
        int? clientId,
        string? clientName)
    {
        // Registered client
        if (clientId.HasValue)
        {
            var client = await _context.Clients
                .AsNoTracking()
                .FirstOrDefaultAsync(x =>
                    x.ClientId == clientId.Value &&
                    !x.IsDeleted);

            if (client == null)
            {
                throw new ArgumentException(
                    "Invalid or deleted ClientId.");
            }

            // Always use actual name from Clients table
            return client.FullName;
        }

        // Guest client
        if (string.IsNullOrWhiteSpace(clientName))
        {
            throw new ArgumentException(
                "ClientName is required when ClientId is null.");
        }

        return clientName.Trim();
    }

    // RESET FEATURED
    private async Task ResetFeaturedAsync(int? excludeId = null)
    {
        var featuredTestimonials = await _context.Testimonials
            .Where(x =>
                x.IsFeatured &&
                !x.IsDeleted &&
                (!excludeId.HasValue ||
                 x.TestimonialId != excludeId.Value))
            .ToListAsync();

        foreach (var item in featuredTestimonials)
        {
            item.IsFeatured = false;
            item.UpdatedAt = DateTime.UtcNow;
        }
    }

    // MAP ENTITY TO DTO
    private static TestimonialResponseDto MapToDto(
        Testimonial testimonial)
    {
        return new TestimonialResponseDto
        {
            TestimonialId = testimonial.TestimonialId,
            ClientId = testimonial.ClientId,
            ClientName = testimonial.ClientName,
            Rating = testimonial.Rating,
            Review = testimonial.Review,
            IsApproved = testimonial.IsApproved,
            IsFeatured = testimonial.IsFeatured,
            IsActive = testimonial.IsActive,
            IsDeleted = testimonial.IsDeleted,
            CreatedAt = testimonial.CreatedAt,
            UpdatedAt = testimonial.UpdatedAt
        };
    }
}
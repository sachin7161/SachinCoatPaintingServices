using Microsoft.AspNetCore.Http;

namespace SachinCoat.Application.DTOs;

public class MediaFileCreateDto
{
    public IFormFile File { get; set; } = null!;
}
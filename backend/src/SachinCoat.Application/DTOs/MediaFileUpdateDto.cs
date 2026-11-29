using Microsoft.AspNetCore.Http;

namespace SachinCoat.Application.DTOs;

public class MediaFileUpdateDto
{
    public IFormFile? File { get; set; }
}
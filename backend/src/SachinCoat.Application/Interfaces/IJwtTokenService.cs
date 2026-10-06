using System;
using System.Collections.Generic;
using System.Text;

namespace SachinCoat.Application.Interfaces
{
    public interface IJwtTokenService
    {
        Task<string> GenerateTokenAsync(string userId,string email,string fullName,IList<string> roles);
    }
}

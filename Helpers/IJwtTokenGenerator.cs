using LibraryManagement.Models;

namespace LibraryManagement.Helpers;

public interface IJwtTokenGenerator
{
    string GenerateToken(User user);
}

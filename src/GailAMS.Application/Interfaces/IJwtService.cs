using GailAMS.Domain.Entities;

namespace GailAMS.Application.Interfaces;

public interface IJwtService
{
    string GenerateToken(User user, List<string> permissions);
}

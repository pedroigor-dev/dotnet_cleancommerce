using CleanCommerce.Domain.Entities;

namespace CleanCommerce.Domain.Interfaces;

public interface ITokenService
{
    string GenerateToken(User user);
}

using DemoGraphQLEFMongoDB.Domain.Entities;
using System.Security.Claims;

namespace DemoGraphQLEFMongoDB.Application.Security
{
    public interface ITokenService
    {
        string GenerateToken(Usuario user, IEnumerable<Claim> claims);
    }
}

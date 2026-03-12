using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using BellezaPro.Domain.Entities;
using BellezaPro.Shared.Models;
using BellezaPro.Shared.Options;
using BellezaPro.Shared.Security;
using Microsoft.Extensions.Caching.Memory;

namespace BellezaPro.Infrastructure.Security
{
    public class TokenService
    {
        private TokenConfigurations _tokenConfigurations;
        private SigningConfigurations _signingConfigurations;
        private IMemoryCache _memoryCache;

        public TokenService(
            TokenConfigurations tokenConfigurations,
            SigningConfigurations signingConfigurations,
            IMemoryCache memoryCache)
        {
            _tokenConfigurations = tokenConfigurations;
            _signingConfigurations = signingConfigurations;
            _memoryCache = memoryCache;
        }

        public Token GenerateToken(Usuario usuario, bool includeTokensInResponse = false)
        {
            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier, usuario.Id.ToString()),
                new Claim(ClaimTypes.Name, usuario.Nome),
                new Claim(ClaimTypes.Email, usuario.Email),
                new Claim(ClaimTypes.Role, usuario.Perfil.Nome),
                new Claim(JwtRegisteredClaimNames.Sub, usuario.Id.ToString()),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
                new Claim(JwtRegisteredClaimNames.Name, usuario.Nome),
                new Claim("nome_curto", usuario.NomeCurto),
                new Claim("user_name", usuario.Email)
            };

            DateTime creationDate = DateTime.Now;
            DateTime expirationDate = creationDate + TimeSpan.FromMinutes(_tokenConfigurations.ValidateMinutesToken);
            DateTime refreshTokenExpiration = creationDate + TimeSpan.FromDays(_tokenConfigurations.RefreshTokenExpiration);

            var handler = new JwtSecurityTokenHandler();

            var securityToken = new JwtSecurityToken(
                    issuer: _tokenConfigurations.Issuer,
                    audience: _tokenConfigurations.Audience,
                    claims: claims,
                    expires: expirationDate,
                    signingCredentials: _signingConfigurations.SigningCredentials
                );
                       
            var token = handler.WriteToken(securityToken);

            var tokenResponse = new Token
            {
                Authenticated = true,
                Created = creationDate.ToString("yyyy-MM-dd HH:mm:ss"),
                Expiration = expirationDate.ToString("yyyy-MM-dd HH:mm:ss"),
                AccessToken = token,
                RefreshToken = Guid.NewGuid().ToString().Replace("-", string.Empty),                
                UserName = usuario.Email,                
                Message = "OK"
            };

            var refreshTokenData = new RefreshTokenData
            {
                RefreshToken = tokenResponse.RefreshToken,
                UserName = usuario.Email
            };

            //var finalExpiration = TimeSpan.FromHours(_tokenConfigurations.FinalExpirationRefresh);

            var cacheOptions = new MemoryCacheEntryOptions()
                .SetSlidingExpiration(TimeSpan.FromDays(4))
                .SetAbsoluteExpiration(refreshTokenExpiration);

            _memoryCache.Set(usuario.Email, refreshTokenData, cacheOptions);

            return tokenResponse;
        }
    }
}

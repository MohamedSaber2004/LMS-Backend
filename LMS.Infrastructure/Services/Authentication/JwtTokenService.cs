using LMS.Application.Common.Interfaces;
using LMS.Application.Common.Options;
using LMS.Application.Common.Security;
using LMS.Domain.Entities;
using LMS.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace LMS.Infrastructure.Services.Authentication
{
    public class JwtTokenService : IJwtTokenService
    {
        private readonly JwtSettings _settings;
        private readonly ILmsDbContext _context;

        public JwtTokenService(
            IOptions<JwtSettings> settings,
            ILmsDbContext context)
        {
            _settings = settings.Value;
            _context = context;
        }

        public async Task<string> GenerateAccessToken(
            ApplicationUser user,
            IList<string> roles,
            CancellationToken cancellationToken = default)
        {
            var claims = new List<Claim>
        {
            new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
            new Claim(JwtRegisteredClaimNames.Email, user.Email!),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
            new Claim("FullName", user.FullName)
        };

            var userTypesMask = 0;
            var hasKnownRole = false;

            foreach (var role in roles)
            {
                if (Enum.TryParse<UserType>(role, ignoreCase: true, out var userType)
                    && Enum.IsDefined(typeof(UserType), userType))
                {
                    hasKnownRole = true;
                    userTypesMask |= (int)userType;
                }
            }

            if (hasKnownRole)
            {
                claims.Add(new Claim("UserTypes", userTypesMask.ToString()));
            }

            claims.Add(new Claim("TokenVersion", user.TokenVersion.ToString()));

            foreach (var role in roles)
            {
                claims.Add(new Claim("role", role));
            }

            var isInstructorRole = roles.Any(r => string.Equals(r, nameof(UserType.Instructor), StringComparison.OrdinalIgnoreCase));
            var isInstructorApproved = false;

            if (isInstructorRole)
            {
                var isApproved = await _context.InstructorApplications
                    .AsNoTracking()
                    .AnyAsync(a => a.Instructor.UserId == user.Id
                                   && a.Status == InstructorApplicationStatus.Approved,
                              cancellationToken);

                isInstructorApproved = isApproved && user.EmailConfirmed;
            }

            claims.Add(new Claim("IsInstructorApproved", isInstructorApproved ? "true" : "false"));
            claims.Add(new Claim("IsEmailVerified", user.EmailConfirmed ? "true" : "false"));

            var isSuperAdmin = roles.Any(role => string.Equals(role, nameof(UserType.Admin), StringComparison.OrdinalIgnoreCase));

            if (!isSuperAdmin)
            {
                var grantedPermissions = await _context.AdminPermissionGrants
                    .AsNoTracking()
                    .Where(grant => grant.UserId == user.Id)
                    .Select(grant => grant.Permission)
                    .ToListAsync(cancellationToken);

                foreach (var permission in grantedPermissions)
                {
                    claims.Add(new Claim(PermissionCatalog.ClaimType, ((int)permission).ToString()));
                }
            }

            foreach (var audience in GetAudiences())
            {
                claims.Add(new Claim(JwtRegisteredClaimNames.Aud, audience));
            }

            var secret = _settings.Secret;
            var issuer = _settings.Issuer;
            var expiryDays = _settings.ExpiryInDays;

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secret));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
            var expiry = DateTime.UtcNow.AddDays(expiryDays);

            var token = new JwtSecurityToken(
                issuer,
                null,
                claims,
                expires: expiry,
                signingCredentials: creds);

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        private string[] GetAudiences()
        {
            return !string.IsNullOrWhiteSpace(_settings.Audience)
                ? _settings.Audience.Split(new[] { ',', ';' }, StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                : Array.Empty<string>();
        }

        public string GenerateRefreshToken(ApplicationUser user)
        {
            var claims = new List<Claim>
            {
                new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
                new Claim("TokenType", "RefreshToken")
            };

            foreach (var audience in GetAudiences())
            {
                claims.Add(new Claim(JwtRegisteredClaimNames.Aud, audience));
            }

            var secret = _settings.Secret;
            var issuer = _settings.Issuer;
            var refreshDays = _settings.RefreshTokenExpiryDays > 0 ? _settings.RefreshTokenExpiryDays : 30;

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secret));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
            var expiry = DateTime.UtcNow.AddDays(refreshDays);

            var token = new JwtSecurityToken(
                issuer,
                null,
                claims,
                expires: expiry,
                signingCredentials: creds);

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        public Guid? ValidateRefreshToken(string token)
        {
            if (string.IsNullOrWhiteSpace(token))
                return null;

            try
            {
                var handler = new JwtSecurityTokenHandler();
                var principal = handler.ValidateToken(token, new TokenValidationParameters
                {
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_settings.Secret)),
                    ValidateIssuer = !string.IsNullOrWhiteSpace(_settings.Issuer),
                    ValidIssuer = _settings.Issuer,
                    ValidateAudience = GetAudiences().Length > 0,
                    ValidAudiences = GetAudiences(),
                    ValidateLifetime = true,
                    RequireExpirationTime = true,
                    ClockSkew = TimeSpan.Zero
                }, out _);

                if (principal.FindFirst("TokenType")?.Value != "RefreshToken")
                    return null;

                var subject = principal.FindFirst(JwtRegisteredClaimNames.Sub)?.Value
                    ?? principal.FindFirst(ClaimTypes.NameIdentifier)?.Value;

                return Guid.TryParse(subject, out var userId) ? userId : null;
            }
            catch
            {
                return null;
            }
        }
    }
}

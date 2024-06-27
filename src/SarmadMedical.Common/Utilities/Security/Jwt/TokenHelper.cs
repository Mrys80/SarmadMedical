using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using SarmadMedical.Common.Abstracts;
using SarmadMedical.Common.Entities.Dto;
using SarmadMedical.Common.Entities.Entities;
using SarmadMedical.Common.Utilities.Assistant;
using SarmadMedical.Common.Utilities.Extensions;
using SarmadMedical.Common.Utilities.Security.Encryption;
using SarmadMedical.Common.Utilities.Settings;

namespace SarmadMedical.Common.Utilities.Security.Jwt
{
    public class TokenHelper : ITokenHelper, IScopedDependency
    {
        private DateTime _accessTokenExpirationTime;
        private readonly JwtSetting _jwtSetting;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public TokenHelper(
            IHttpContextAccessor httpContextAccessor, IOptionsSnapshot<Setting> setting)
        {
            _jwtSetting = setting.Value.JwtSetting;
            _httpContextAccessor = httpContextAccessor;
        }

        public AccessToken CreateToken(User user, IEnumerable<RoleDto> roles, string sessionId)
        {
            _accessTokenExpirationTime = DateTime.Now.AddMinutes(_jwtSetting.ExpirationMinutes);
            var securityKey = SecurityKeyHelper.CreateSecurityKey(_jwtSetting.SecretKey);
            var signingCredentials = SigningCredentialsHelper.CreateSigningCredentials(securityKey);
            var jwt = CreateJwtSecurityToken(user, signingCredentials, roles, sessionId);
            var jwtTokenHandler = new JwtSecurityTokenHandler();
            var token = jwtTokenHandler.WriteToken(jwt);

            return new AccessToken {Token = token, Expiration = _accessTokenExpirationTime};
        }

        private JwtSecurityToken CreateJwtSecurityToken(User user, SigningCredentials signingCredentials,
            IEnumerable<RoleDto> roles, string sessionId)
        {
            JwtSecurityToken jwt = new
            (
                issuer: _jwtSetting.Issuer,
                audience: _jwtSetting.Audience,
                claims: SetClaim(user, roles, sessionId),
                notBefore: DateTime.Now,
                expires: _accessTokenExpirationTime,
                signingCredentials: signingCredentials
            );

            return jwt;
        }

        private IEnumerable<Claim> SetClaim(User user, IEnumerable<RoleDto> roles, string sessionId)
        {
            List<Claim> claims = new();
            claims.AddUsername(user.Username);
            claims.AddSessionId(sessionId);
            claims.AddNameIdentifier(user.Id.ToString());
            claims.AddRoles(roles.Select(o => o.Title).ToArray());

            return claims;
        }

        public CurrentUser CurrentUser => AccessTokenHelper.GetCurrentUser(_httpContextAccessor.HttpContext);
        public List<string> UserRoles => AccessTokenHelper.GetRoles(_httpContextAccessor.HttpContext);
    }
}
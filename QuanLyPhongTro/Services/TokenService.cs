using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Microsoft.IdentityModel.Tokens;
using QuanLyPhongTro.Services;

namespace QuanLyPhongTro.Services
{
    public class TokenService
    {
        private readonly IConfiguration _configuration;
        private readonly RoleService _roleService;

        public TokenService(IConfiguration configuration, RoleService roleService)
        {
            _configuration = configuration;
            _roleService = roleService;
        }

        public string GenerateAccessToken(string idUser, string idRole)
        {
            try
            {
                var jwtSettings = _configuration.GetSection("Jwt");
                var secretKey = _configuration["Jwt:Key"];

                // ✅ Debug 1: Kiểm tra giá trị của secretKey
                if (string.IsNullOrEmpty(secretKey))
                {
                    return "❌ Lỗi: Không tìm thấy key trong cấu hình.";
                }

                var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey));

                var role = _roleService.GetRoleByID(idRole);

                // ✅ Debug 2: Kiểm tra giá trị claims
                var claims = new[]
                {
                    new Claim(JwtRegisteredClaimNames.Sub, idUser ?? "null"),
                    new Claim(ClaimTypes.Role, role.TenRole ?? "null"),
                    new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
                };

                // ✅ Debug 3: Kiểm tra ExpireMinutes
                if (!double.TryParse(jwtSettings["ExpireMinutes"], out double expireMinutes))
                {
                    expireMinutes = 30;
                }

                var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

                var token = new JwtSecurityToken(
                    issuer: jwtSettings["Issuer"] ?? "Issuer null",
                    audience: jwtSettings["Audience"] ?? "Audience null",
                    claims: claims,
                    expires: DateTime.UtcNow.AddMinutes(expireMinutes),
                    signingCredentials: credentials
                );

                return new JwtSecurityTokenHandler().WriteToken(token);
            }
            catch (Exception ex)
            {
                return $"❌ Lỗi: {ex.Message}\nStackTrace: {ex.StackTrace}";
            }
        }
    }
}

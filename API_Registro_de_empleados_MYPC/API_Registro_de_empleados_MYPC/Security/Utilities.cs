using CAPA_ENTIDAD;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using CAPA_ENTIDAD;
using CAPA_DATO;

namespace API_Registro_de_empleados_MYPC.Security
{
    public class Utilities
    {

            private readonly IConfiguration _configuration;

            public Utilities(IConfiguration configuration)
            {
                _configuration = configuration;
            }

        public string EncryptSHA256(string text)
        {
            using (SHA256 sha256SHA = SHA256.Create())
            {
                byte[] bytes = sha256SHA.ComputeHash(Encoding.UTF8.GetBytes(text));
                StringBuilder builder = new StringBuilder();

                for (int i = 0; i < bytes.Length; i++)
                {
                    builder.Append(bytes[i].ToString("x2"));
                }

                return builder.ToString();
            }
        }

        public string generarJWT(UsuarioDTO user)
        {
            var userClaims = new[]
            {
                 new Claim("Id_Usuario", user.Id_Persona.ToString()),
                new Claim(ClaimTypes.NameIdentifier, user.Id_Persona.ToString()),
                new Claim(ClaimTypes.Name, user.Usuario),
                new Claim(ClaimTypes.Role, user.Rol) 
            };

            var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["Jwt:key"]!));
            var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

            var jwtToken = new JwtSecurityToken(
                issuer: _configuration["Jwt:issuer"],
                audience: _configuration["Jwt:audience"],
                claims: userClaims,
                expires: DateTime.UtcNow.AddMinutes(10),
                signingCredentials: credentials
            );

            return new JwtSecurityTokenHandler().WriteToken(jwtToken);
        }

    }
};

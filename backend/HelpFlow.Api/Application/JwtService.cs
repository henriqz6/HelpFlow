using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using HelpFlow.Domain;
using Microsoft.IdentityModel.Tokens;
namespace HelpFlow.Application;
public interface IJwtService { string Generate(User user); }
public class JwtService(IConfiguration config):IJwtService {
    public string Generate(User user){var key=config["Jwt:Secret"]??"HelpFlow-chave-local-segura-com-mais-de-32-caracteres";var claims=new[]{new Claim(ClaimTypes.NameIdentifier,user.Id.ToString()),new Claim(ClaimTypes.Name,user.Name),new Claim(ClaimTypes.Email,user.Email),new Claim(ClaimTypes.Role,user.Role.ToString())};var token=new JwtSecurityToken(claims:claims,expires:DateTime.UtcNow.AddHours(8),signingCredentials:new SigningCredentials(new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key)),SecurityAlgorithms.HmacSha256));return new JwtSecurityTokenHandler().WriteToken(token);}
}


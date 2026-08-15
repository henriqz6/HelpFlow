using HelpFlow.Application;
using HelpFlow.Domain;
using HelpFlow.Infrastructure;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
namespace HelpFlow.Api;
[ApiController,Route("api/auth")]
public class AuthController(HelpFlowDbContext db,IJwtService jwt,IPasswordHasher<User> hasher):ControllerBase {
    [HttpPost("register")]
    public async Task<IActionResult> Register(RegisterRequest input){if(input.Name.Trim().Length<3||input.Password.Length<8)return BadRequest(new{message="Nome e senha de pelo menos 8 caracteres são obrigatórios."});if(await db.Users.AnyAsync(x=>x.Email==input.Email.ToLower()))return Conflict(new{message="Este e-mail já está cadastrado."});var u=new User{Name=input.Name.Trim(),Email=input.Email.Trim().ToLower(),Role=UserRole.Requester};u.PasswordHash=hasher.HashPassword(u,input.Password);db.Users.Add(u);await db.SaveChangesAsync();return StatusCode(201,Session(u));}
    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginRequest input){var u=await db.Users.FirstOrDefaultAsync(x=>x.Email==input.Email.ToLower()&&x.Active);if(u==null||hasher.VerifyHashedPassword(u,u.PasswordHash,input.Password)==PasswordVerificationResult.Failed)return Unauthorized(new{message="E-mail ou senha inválidos."});return Ok(Session(u));}
    [Authorize,HttpGet("me")] public async Task<IActionResult> Me()=>Ok(UserView(await db.Users.FindAsync(User.UserId())??throw new KeyNotFoundException()));
    [Authorize,HttpPut("profile")]
    public async Task<IActionResult> Profile(UpdateProfileRequest input){if(input.Name.Trim().Length<3)return BadRequest(new{message="Informe um nome válido."});var u=await db.Users.FindAsync(User.UserId())??throw new KeyNotFoundException();u.Name=input.Name.Trim();await db.SaveChangesAsync();return Ok(UserView(u));}
    [Authorize,HttpPost("change-password")]
    public async Task<IActionResult> Password(ChangePasswordRequest input){var u=await db.Users.FindAsync(User.UserId())??throw new KeyNotFoundException();if(hasher.VerifyHashedPassword(u,u.PasswordHash,input.CurrentPassword)==PasswordVerificationResult.Failed)return BadRequest(new{message="Senha atual incorreta."});if(input.NewPassword.Length<8)return BadRequest(new{message="A nova senha deve ter pelo menos 8 caracteres."});u.PasswordHash=hasher.HashPassword(u,input.NewPassword);await db.SaveChangesAsync();return NoContent();}
    object Session(User u)=>new{token=jwt.Generate(u),user=UserView(u)};
    static object UserView(User u)=>new{id=u.Id,name=u.Name,email=u.Email,role=u.Role.ToString(),active=u.Active,teamId=u.TeamId};
}


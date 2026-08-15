using HelpFlow.Application;
using HelpFlow.Domain;
using HelpFlow.Infrastructure;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
namespace HelpFlow.Api;
[ApiController,Authorize(Roles="Administrator"),Route("api/admin")]
public class AdminController(HelpFlowDbContext db):ControllerBase {
    [HttpGet("users")] public async Task<IActionResult> Users()=>Ok(await db.Users.AsNoTracking().Include(x=>x.Team).OrderBy(x=>x.Name).Select(x=>new{x.Id,x.Name,x.Email,role=x.Role.ToString(),x.Active,x.TeamId,team=x.Team!=null?x.Team.Name:null}).ToListAsync());
    [HttpPatch("users/{id:int}")]
    public async Task<IActionResult> UserUpdate(int id,UserUpdateRequest input){var u=await db.Users.FindAsync(id)??throw new KeyNotFoundException("Usuário não encontrado.");if(u.Id==User.UserId()&&!input.Active)return BadRequest(new{message="Você não pode desativar a própria conta."});if(input.TeamId!=null&&!await db.Teams.AnyAsync(x=>x.Id==input.TeamId))return BadRequest(new{message="Equipe inválida."});u.Role=input.Role;u.TeamId=input.TeamId;u.Active=input.Active;await db.SaveChangesAsync();return NoContent();}
    [HttpGet("categories")] public async Task<IActionResult> Categories()=>Ok(await db.Categories.AsNoTracking().OrderBy(x=>x.Name).ToListAsync());
    [HttpPost("categories")] public async Task<IActionResult> CategoryCreate(CategoryRequest i){var c=new Category{Name=i.Name.Trim(),Description=i.Description.Trim(),Active=i.Active};db.Categories.Add(c);await db.SaveChangesAsync();return StatusCode(201,c);}
    [HttpPut("categories/{id:int}")] public async Task<IActionResult> CategoryUpdate(int id,CategoryRequest i){var c=await db.Categories.FindAsync(id)??throw new KeyNotFoundException();c.Name=i.Name.Trim();c.Description=i.Description.Trim();c.Active=i.Active;await db.SaveChangesAsync();return Ok(c);}
    [HttpGet("teams")] public async Task<IActionResult> Teams()=>Ok(await db.Teams.AsNoTracking().OrderBy(x=>x.Name).ToListAsync());
    [HttpPost("teams")] public async Task<IActionResult> TeamCreate(TeamRequest i){var t=new Team{Name=i.Name.Trim(),Description=i.Description.Trim(),Active=i.Active};db.Teams.Add(t);await db.SaveChangesAsync();return StatusCode(201,t);}
    [HttpPut("teams/{id:int}")] public async Task<IActionResult> TeamUpdate(int id,TeamRequest i){var t=await db.Teams.FindAsync(id)??throw new KeyNotFoundException();t.Name=i.Name.Trim();t.Description=i.Description.Trim();t.Active=i.Active;await db.SaveChangesAsync();return Ok(t);}
    [HttpGet("settings")] public async Task<IActionResult> Settings()=>Ok(await db.Settings.AsNoTracking().ToDictionaryAsync(x=>x.Key,x=>x.Value));
    [HttpPatch("settings/reopen-days")] public async Task<IActionResult> ReopenDays([FromBody]Dictionary<string,int> body){var days=Math.Clamp(body.GetValueOrDefault("days",7),1,30);var s=await db.Settings.FirstAsync(x=>x.Key=="ReopenDays");s.Value=days.ToString();await db.SaveChangesAsync();return Ok(new{days});}
}


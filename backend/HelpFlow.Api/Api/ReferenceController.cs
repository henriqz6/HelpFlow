using HelpFlow.Domain;
using HelpFlow.Infrastructure;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
namespace HelpFlow.Api;
[ApiController,Authorize,Route("api/reference")]
public class ReferenceController(HelpFlowDbContext db):ControllerBase {
    [HttpGet("categories")] public async Task<IActionResult> Categories()=>Ok(await db.Categories.AsNoTracking().OrderBy(x=>x.Name).ToListAsync());
    [Authorize(Roles="Technician,Administrator"),HttpGet("technicians")] public async Task<IActionResult> Technicians()=>Ok(await db.Users.AsNoTracking().Where(x=>x.Active&&(x.Role==UserRole.Technician||x.Role==UserRole.Administrator)).OrderBy(x=>x.Name).Select(x=>new{x.Id,x.Name,x.Email,role=x.Role.ToString(),x.Active,x.TeamId}).ToListAsync());
}

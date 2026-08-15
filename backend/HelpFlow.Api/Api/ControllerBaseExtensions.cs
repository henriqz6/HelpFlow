using System.Security.Claims;
namespace HelpFlow.Api;
public static class ControllerBaseExtensions {
    public static int UserId(this ClaimsPrincipal user)=>int.Parse(user.FindFirstValue(ClaimTypes.NameIdentifier)!);
    public static string UserRole(this ClaimsPrincipal user)=>user.FindFirstValue(ClaimTypes.Role)!;
}


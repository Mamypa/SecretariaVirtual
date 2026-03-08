using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using MeuProjeto.Api.Contracts.Users;
using MeuProjeto.Infrastructure.Identity;

namespace MeuProjeto.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Admin")]
public class UsersController : ControllerBase
{
    private readonly UserManager<AppUser> _userManager;
    private readonly RoleManager<IdentityRole<Guid>> _roleManager;

    public UsersController(UserManager<AppUser> userManager, RoleManager<IdentityRole<Guid>> roleManager)
    {
        _userManager = userManager;
        _roleManager = roleManager;
    }

    [HttpPost("assign-role")]
    public async Task<IActionResult> AssignRole(AssignRoleRequest request)
    {
        var user = await _userManager.FindByEmailAsync(request.Email);
        if (user is null)
        {
            return NotFound();
        }

        if (!await _roleManager.RoleExistsAsync(request.Role))
        {
            await _roleManager.CreateAsync(new IdentityRole<Guid>(request.Role));
        }

        var result = await _userManager.AddToRoleAsync(user, request.Role);
        return result.Succeeded ? Ok() : BadRequest(result.Errors);
    }

    [HttpPost("add-claim")]
    public async Task<IActionResult> AddClaim(AddClaimRequest request)
    {
        var user = await _userManager.FindByEmailAsync(request.Email);
        if (user is null)
        {
            return NotFound();
        }

        var result = await _userManager.AddClaimAsync(user, new Claim(request.Type, request.Value));
        return result.Succeeded ? Ok() : BadRequest(result.Errors);
    }
}

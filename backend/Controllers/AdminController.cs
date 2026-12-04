using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using KutuphaneAPI.Models;

namespace KutuphaneAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Admin")]
public class AdminController : ControllerBase
{
    private readonly UserManager<AppUser> _userManager;
    private readonly RoleManager<IdentityRole> _roleManager;

    public AdminController(
        UserManager<AppUser> userManager,
        RoleManager<IdentityRole> roleManager)
    {
        _userManager = userManager;
        _roleManager = roleManager;
    }

    [HttpPost("make-admin")]
    public async Task<IActionResult> MakeAdmin(string email)
    {
        if (!await _roleManager.RoleExistsAsync("Admin"))
            await _roleManager.CreateAsync(new IdentityRole("Admin"));

        var user = await _userManager.FindByEmailAsync(email);

        if (user == null)
            return NotFound("Kullanıcı bulunamadı.");

        await _userManager.AddToRoleAsync(user, "Admin");

        return Ok("Kullanıcı admin yapıldı.");
    }
}
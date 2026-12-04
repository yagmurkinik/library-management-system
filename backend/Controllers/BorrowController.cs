using KutuphaneAPI.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace KutuphaneAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
public class BorrowController : ControllerBase
{
    private readonly IBorrowService _borrowService;

    public BorrowController(IBorrowService borrowService)
    {
        _borrowService = borrowService;
    }

    [HttpPost("{bookId}")]
    public IActionResult BorrowBook(int bookId)
    {
        string userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value!;

        var result = _borrowService.BorrowBook(bookId, userId);

        if (!result)
            return BadRequest("Kitap ödünç alınamadı.");

        return Ok("Kitap ödünç alındı.");
    }

    [HttpPost("return/{bookId}")]
    public IActionResult ReturnBook(int bookId)
    {
        string userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value!;

        var result = _borrowService.ReturnBook(bookId, userId);

        if (!result)
            return BadRequest("Kitap iade edilemedi.");

        return Ok("Kitap iade edildi.");
    }

    [HttpGet("my-books")]
    public IActionResult GetMyBooks()
    {
        string userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value!;

        return Ok(_borrowService.GetMyBooks(userId));
    }
}
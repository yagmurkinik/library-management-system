using KutuphaneAPI.Models;
using KutuphaneAPI.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Mvc;

namespace KutuphaneAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BooksController : ControllerBase
{
    private readonly IBookService _bookService;

    public BooksController(IBookService bookService)
    {
        _bookService = bookService;
    }

    [HttpGet]
    public IActionResult GetBooks()
    {
        return Ok(_bookService.GetBooks());
    }

    [HttpPost]
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    public IActionResult AddBook(Book book)
    {
        var result = _bookService.AddBook(book);
        return Ok(result);
    }

    [HttpPut("{id}")]
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    public IActionResult UpdateBook(int id, Book updatedBook)
    {
        var result = _bookService.UpdateBook(id, updatedBook);

        if (result == null)
            return NotFound("Kitap bulunamadı.");

        return Ok(result);
    }

    [HttpDelete("{id}")]
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    public IActionResult DeleteBook(int id)
    {
        var result = _bookService.DeleteBook(id);

        if (!result)
            return NotFound("Kitap bulunamadı.");

        return Ok("Kitap silindi.");
    }
}
using KutuphaneAPI.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace KutuphaneAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(AuthenticationSchemes = "Bearer")]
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
        try
        {
            string? userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrEmpty(userId))
                return Unauthorized("Kullanıcı bulunamadı.");

            var result = _borrowService.BorrowBook(bookId, userId);

            if (!result)
                return BadRequest("Kitap ödünç alınamadı.");

            return Ok("Kitap ödünç alındı.");
        }
        catch (Exception ex)
        {
            return BadRequest(ex.ToString());
        }
    }

    [HttpPost("return/{bookId}")]
    public IActionResult ReturnBook(int bookId)
    {
        string? userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        if (string.IsNullOrEmpty(userId))
            return Unauthorized("Kullanıcı bulunamadı.");

        var result = _borrowService.ReturnBook(bookId, userId);

        if (!result)
            return BadRequest("Kitap iade edilemedi.");

        return Ok("Kitap iade edildi.");
    }

    [HttpGet("my-books")]
    public IActionResult GetMyBooks()
    {
        string? userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        if (string.IsNullOrEmpty(userId))
            return Unauthorized("Kullanıcı bulunamadı.");

        return Ok(_borrowService.GetMyBooks(userId));
    }
}
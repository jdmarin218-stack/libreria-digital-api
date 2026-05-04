using System.Security.Claims;
using LibreriaDigital.API.DTOs;
using LibreriaDigital.API.Models;
using LibreriaDigital.API.Repositories.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LibreriaDigital.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class BooksController : ControllerBase
{
    private readonly IBookRepository _books;
    public BooksController(IBookRepository books) => _books = books;

    private int CurrentUserId =>
        int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    [HttpGet]
    public async Task<ActionResult<IEnumerable<BookDto>>> GetMyBooks()
    {
        var books = await _books.GetByUserIdAsync(CurrentUserId);
        return Ok(books.Select(ToBookDto));
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<BookDto>> GetBook(int id)
    {
        var book = await _books.GetByIdAsync(id, CurrentUserId);
        return book is null ? NotFound() : Ok(ToBookDto(book));
    }

    [HttpPost]
    public async Task<ActionResult<BookDto>> Create(CreateBookDto dto)
    {
        var book = new Book
        {
            Title           = dto.Title,
            Author          = dto.Author,
            PublicationYear = dto.PublicationYear,
            CoverImageUrl   = dto.CoverImageUrl,
            UserId          = CurrentUserId
        };
        var created = await _books.CreateAsync(book);
        return CreatedAtAction(nameof(GetBook), new { id = created.Id }, ToBookDto(created));
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<BookDto>> Update(int id, UpdateBookDto dto)
    {
        var updated = new Book
        {
            Title           = dto.Title  ?? string.Empty,
            Author          = dto.Author ?? string.Empty,
            PublicationYear = dto.PublicationYear ?? 0,
            CoverImageUrl   = dto.CoverImageUrl
        };
        var book = await _books.UpdateAsync(id, CurrentUserId, updated);
        return book is null ? NotFound() : Ok(ToBookDto(book));
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id) =>
        await _books.DeleteAsync(id, CurrentUserId) ? NoContent() : NotFound();

    [HttpPost("{bookId}/reviews")]
    public async Task<ActionResult<ReviewDto>> AddReview(int bookId, CreateReviewDto dto)
    {
        if (dto.Rating < 1 || dto.Rating > 5)
            return BadRequest(new { message = "El rating debe ser entre 1 y 5" });
        var review = new Review
        {
            BookId  = bookId,
            UserId  = CurrentUserId,
            Rating  = dto.Rating,
            Content = dto.Content
        };
        var created = await _books.AddReviewAsync(review);
        return Ok(ToReviewDto(created));
    }

    [HttpDelete("{bookId}/reviews/{reviewId}")]
    public async Task<IActionResult> DeleteReview(int bookId, int reviewId) =>
        await _books.DeleteReviewAsync(reviewId, CurrentUserId) ? NoContent() : NotFound();

    private static BookDto ToBookDto(Book b)
    {
        var avg = b.Reviews.Any() ? b.Reviews.Average(r => r.Rating) : 0;
        return new BookDto(
            b.Id, b.Title, b.Author, b.PublicationYear,
            b.CoverImageUrl, b.CreatedAt, b.UserId,
            Math.Round(avg, 1),
            b.Reviews.Select(ToReviewDto));
    }

    private static ReviewDto ToReviewDto(Review r) =>
        new(r.Id, r.Rating, r.Content, r.CreatedAt, r.UserId,
            $"{r.User?.FirstName} {r.User?.LastName}".Trim());
}
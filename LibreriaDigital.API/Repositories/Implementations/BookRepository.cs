using LibreriaDigital.API.Data;
using LibreriaDigital.API.Models;
using LibreriaDigital.API.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace LibreriaDigital.API.Repositories.Implementations;

public class BookRepository : IBookRepository
{
    private readonly AppDbContext _db;
    public BookRepository(AppDbContext db) => _db = db;

    public async Task<IEnumerable<Book>> GetByUserIdAsync(int userId) =>
        await _db.Books
            .Where(b => b.UserId == userId)
            .Include(b => b.Reviews)
                .ThenInclude(r => r.User)
            .ToListAsync();

    public async Task<Book?> GetByIdAsync(int id, int userId) =>
        await _db.Books
            .Where(b => b.Id == id && b.UserId == userId)
            .Include(b => b.Reviews)
                .ThenInclude(r => r.User)
            .FirstOrDefaultAsync();

    public async Task<Book> CreateAsync(Book book)
    {
        _db.Books.Add(book);
        await _db.SaveChangesAsync();
        return book;
    }

    public async Task<Book?> UpdateAsync(int id, int userId, Book updated)
    {
        var book = await _db.Books.FirstOrDefaultAsync(b => b.Id == id && b.UserId == userId);
        if (book is null) return null;

        if (!string.IsNullOrEmpty(updated.Title))  book.Title  = updated.Title;
        if (!string.IsNullOrEmpty(updated.Author)) book.Author = updated.Author;
        if (updated.PublicationYear > 0)           book.PublicationYear = updated.PublicationYear;
        if (updated.CoverImageUrl is not null)     book.CoverImageUrl   = updated.CoverImageUrl;

        await _db.SaveChangesAsync();
        return book;
    }

    public async Task<bool> DeleteAsync(int id, int userId)
    {
        var book = await _db.Books.FirstOrDefaultAsync(b => b.Id == id && b.UserId == userId);
        if (book is null) return false;
        _db.Books.Remove(book);
        await _db.SaveChangesAsync();
        return true;
    }

    public async Task<Review> AddReviewAsync(Review review)
    {
        _db.Reviews.Add(review);
        await _db.SaveChangesAsync();
        await _db.Entry(review).Reference(r => r.User).LoadAsync();
        return review;
    }

    public async Task<bool> DeleteReviewAsync(int reviewId, int userId)
    {
        var review = await _db.Reviews.FirstOrDefaultAsync(r => r.Id == reviewId && r.UserId == userId);
        if (review is null) return false;
        _db.Reviews.Remove(review);
        await _db.SaveChangesAsync();
        return true;
    }
}

namespace LibreriaDigital.API.DTOs;

// ─── Auth ────────────────────────────────────────────────────────────────────
public record RegisterDto(string FirstName, string LastName, string Email, string Password);
public record LoginDto   (string Email, string Password);
public record AuthResponseDto(string Token, UserDto User);

// ─── Users ───────────────────────────────────────────────────────────────────
public record UserDto(int Id, string FirstName, string LastName, string Email, DateTime CreatedAt);
public record UpdateUserDto(string? FirstName, string? LastName, string? Email, string? Password);

// ─── Books ───────────────────────────────────────────────────────────────────
public record CreateBookDto(
    string Title,
    string Author,
    int    PublicationYear,
    string? CoverImageUrl);

public record UpdateBookDto(
    string? Title,
    string? Author,
    int?    PublicationYear,
    string? CoverImageUrl);

public record BookDto(
    int      Id,
    string   Title,
    string   Author,
    int      PublicationYear,
    string?  CoverImageUrl,
    DateTime CreatedAt,
    int      UserId,
    double   AverageRating,
    IEnumerable<ReviewDto> Reviews);

// ─── Reviews ─────────────────────────────────────────────────────────────────
public record CreateReviewDto(int Rating, string Content);
public record ReviewDto(int Id, int Rating, string Content, DateTime CreatedAt, int UserId, string UserName);

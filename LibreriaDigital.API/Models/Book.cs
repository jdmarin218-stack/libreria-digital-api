namespace LibreriaDigital.API.Models;

public class Book
{
    public int    Id              { get; set; }
    public string Title           { get; set; } = string.Empty;
    public string Author          { get; set; } = string.Empty;
    public int    PublicationYear { get; set; }
    public string? CoverImageUrl  { get; set; }
    public DateTime CreatedAt    { get; set; } = DateTime.UtcNow;

    public int  UserId { get; set; }
    public User User   { get; set; } = null!;

    public ICollection<Review> Reviews { get; set; } = new List<Review>();
}

public class Review
{
    public int    Id        { get; set; }
    public int    Rating    { get; set; }
    public string Content   { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public int  BookId { get; set; }
    public Book Book   { get; set; } = null!;

    public int  UserId { get; set; }
    public User User   { get; set; } = null!;
}

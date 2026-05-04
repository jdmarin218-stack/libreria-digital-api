using LibreriaDigital.API.Models;

namespace LibreriaDigital.API.Repositories.Interfaces;

public interface IUserRepository
{
    Task<IEnumerable<User>> GetAllAsync();
    Task<User?> GetByIdAsync(int id);
    Task<User?> GetByEmailAsync(string email);
    Task<User>  CreateAsync(User user);
    Task<User?> UpdateAsync(int id, User user);
    Task<bool>  DeleteAsync(int id);
}

public interface IBookRepository
{
    Task<IEnumerable<Book>> GetByUserIdAsync(int userId);
    Task<Book?> GetByIdAsync(int id, int userId);
    Task<Book>  CreateAsync(Book book);
    Task<Book?> UpdateAsync(int id, int userId, Book book);
    Task<bool>  DeleteAsync(int id, int userId);
    Task<Review>  AddReviewAsync(Review review);
    Task<bool>    DeleteReviewAsync(int reviewId, int userId);
}

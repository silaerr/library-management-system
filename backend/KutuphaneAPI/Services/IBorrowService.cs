using KutuphaneAPI.Models;

namespace KutuphaneAPI.Services
{
    public interface IBorrowService
    {
        bool BorrowBook(int bookId, string userId);

        bool ReturnBook(int bookId, string userId);

        List<BorrowRecord> GetMyBooks(string userId);
    }
}

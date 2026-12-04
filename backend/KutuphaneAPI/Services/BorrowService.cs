using KutuphaneAPI.Models;
using KutuphaneAPI.Repositories;

namespace KutuphaneAPI.Services;

public class BorrowService : IBorrowService
{
    private readonly IBorrowRepository _borrowRepository;

    public BorrowService(IBorrowRepository borrowRepository)
    {
        _borrowRepository = borrowRepository;
    }

    public bool BorrowBook(int bookId, string userId)
    {
        var book = _borrowRepository.GetBookById(bookId);

        if (book == null || book.Stock <= 0)
            return false;

       var existingRecord = _borrowRepository.GetActiveBorrowRecord(bookId, userId);

        if (existingRecord != null)
            return false;

        book.Stock--;

        var record = new BorrowRecord
        {
            UserId = userId,
            BookId = bookId,
            BorrowDate = DateTime.Now,
            IsReturned = false
        };

        _borrowRepository.AddBorrowRecord(record);
        _borrowRepository.Save();

        return true;
    }

    public bool ReturnBook(int bookId, string userId)
    {
        var record = _borrowRepository.GetActiveBorrowRecord(bookId, userId);

        if (record == null)
            return false;

        var book = _borrowRepository.GetBookById(bookId);

        if (book == null)
            return false;

        record.IsReturned = true;
        book.Stock++;

        _borrowRepository.Save();

        return true;
    }

    public List<BorrowRecord> GetMyBooks(string userId)
    {
        return _borrowRepository.GetMyBorrowRecords(userId);
    }
}
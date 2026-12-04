using KutuphaneAPI.Models;

namespace KutuphaneAPI.Repositories;

public interface IBorrowRepository
{
    Book? GetBookById(int bookId);

    BorrowRecord? GetActiveBorrowRecord(int bookId, string userId);

    List<BorrowRecord> GetMyBorrowRecords(string userId);

    void AddBorrowRecord(BorrowRecord record);

    void Save();
}
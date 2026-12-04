using KutuphaneAPI.Models;

namespace KutuphaneAPI.Services;

public interface IBookService
{
    List<Book> GetBooks();
    Book AddBook(Book book);
    Book? UpdateBook(int id, Book updatedBook);
    bool DeleteBook(int id);
}
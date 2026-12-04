using KutuphaneAPI.Models;
using KutuphaneAPI.Repositories;

namespace KutuphaneAPI.Services;

public class BookService : IBookService
{
    private readonly IBookRepository _bookRepository;

    public BookService(IBookRepository bookRepository)
    {
        _bookRepository = bookRepository;
    }

    public List<Book> GetBooks()
    {
        return _bookRepository.GetAll();
    }

    public Book AddBook(Book book)
    {
        _bookRepository.Add(book);
        _bookRepository.Save();
        return book;
    }

    public Book? UpdateBook(int id, Book updatedBook)
    {
        var book = _bookRepository.GetById(id);

        if (book == null)
            return null;

        book.Name = updatedBook.Name;
        book.Author = updatedBook.Author;
        book.Stock = updatedBook.Stock;

        _bookRepository.Save();

        return book;
    }

    public bool DeleteBook(int id)
    {
        var book = _bookRepository.GetById(id);

        if (book == null)
            return false;

        _bookRepository.Delete(book);
        _bookRepository.Save();

        return true;
    }
}
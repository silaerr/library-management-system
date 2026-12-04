using KutuphaneAPI.Models;

namespace KutuphaneAPI.Repositories;

public interface IBookRepository
{
    List<Book> GetAll();
    Book? GetById(int id);
    void Add(Book book);
    void Update(Book book);
    void Delete(Book book);
    void Save();
}
using KutuphaneAPI.Data; //başka dosyadaki sınıfları kullanmak için AddDbcontext sınıfı. AddDbcontext sınıfı ise entity framework core veritabanına bağlanır
using KutuphaneAPI.Models; // model sınıfları book,borrowrecord gibi sınıflar namespace içinde olabilir
using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace KutuphaneAPI.Repositories 
{
    public class BorrowRepository : IBorrowRepository // borrowrepository sınıfı iborrowrepository adlı interfaci kıllanıyor demek
    {
        private readonly AppDbContext _context; //context değişkeni veritabanı bağlantısını temsil eden bir değişken tanımlanmış
        // redonly bu değişkenin sadece construvtor içinde atanabilir. Sonradan başka bir nesneye değiştirilemez.
        public BorrowRepository(AppDbContext context)
        {
            _context = context;
        }// bu kısım constructordır yani sınıftan nesne oluşturulunca otomatik çalışan metottur.

        public Book? GetBookById(int bookId) //bookid değerine göre kitabı bulur. geriye book döner. ? kitabu bulmazsam null dönebilir diye.
        {
            return _context.Books.Find(bookId);
        }

        public BorrowRecord? GetActiveBorrowRecord(int bookId, string userId)
        {
            return _context.BorrowRecords
                .FirstOrDefault(x =>
                    x.BookId == bookId &&
                    x.UserId == userId &&
                    x.IsReturned == false);
        }// kullanıcı hala bir kitabı ödünç aldı mı almadı mı. aktif kitap ödünç alınmış ama iade edilmemiş.


        public List<BorrowRecord> GetMyBorrowRecords(string userId)
        {
          return _context.BorrowRecords
         .Include(x => x.Book)
        .Where(x => x.UserId == userId && x.IsReturned == false)
         .ToList();
        } // kullanıcının bütün ödünçlerini gösterir.

        public void AddBorrowRecord(BorrowRecord record)
        {
            _context.BorrowRecords.Add(record);
        } // eyni bir ödünç alma kaydı ekler.

        public void Save()
        {
            _context.SaveChanges();
        }// yapılan değişiklikleri veritabanına kaydeder.
    }
}

using Microsoft.EntityFrameworkCore;
using KutuphaneAPI.Data;
using KutuphaneAPI.Models;
using System.Linq;

namespace KutuphaneAPI.Repositories;

public class BorrowRepository : IBorrowRepository
{
    private readonly AppDbContext _context;

    public BorrowRepository(AppDbContext context)
{
    _context = context;
}

public Book? GetBookById(int bookId)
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
}
    public List<BorrowRecord> GetMyBorrowRecords(string userId)
    {
        return _context.BorrowRecords
            .Include(x => x.Book)
            .Where(x => x.UserId == userId && x.IsReturned == false)
            .ToList();
    }

    public void AddBorrowRecord(BorrowRecord record)
    {
        _context.BorrowRecords.Add(record);
    }
    public void Save()
    {
        _context.SaveChanges();

    }
}

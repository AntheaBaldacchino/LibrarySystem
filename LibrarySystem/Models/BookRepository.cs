using System.Collections.Generic;
using System.Linq;
namespace LibrarySystem.Models;

public class BookRepository
{
    private readonly LibraryDbContext _context;


    public BookRepository(LibraryDbContext context)
    {
        _context = context;
    }

    public List<Book> GetAll() => _context.Books.ToList();

    public Book GetById(int id) => _context.Books.FirstOrDefault(b => b.Id == id);

}

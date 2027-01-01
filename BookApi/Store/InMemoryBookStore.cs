using BookApi.Models;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace BookApi.Store
{
  public class InMemoryBookStore : IBookStore
  {
    private List<Book> _books = new();
    private int _lastId;

    public Task<Book> AddBook(NewBook newBook)
    {
      var book = new Book {
        Id = Interlocked.Increment(ref _lastId),
        Title = newBook.Title,
        Author = newBook.Author,
        Summary = newBook.Summary,
        Type = newBook.Type,
      };
      _books.Add(book);
      return Task.FromResult(book);
    }

    public Task<Book> GetBook(int id)
    {
      return Task.FromResult(_books.FirstOrDefault(b => b.Id == id));
    }

    public Task<IEnumerable<Book>> GetBooks()
    {
      return Task.FromResult<IEnumerable<Book>>(_books);
    }
  }
}

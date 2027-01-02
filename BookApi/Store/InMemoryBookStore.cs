using BookApi.Models;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace BookApi.Store
{
  // Not for production: the books are lost on a restart, are not shared between instances of the service,
  // and use more and more memory, because their number is not limited.
  // Better: use a database, for example with EF Core. See https://learn.microsoft.com/ef/core/
  public class InMemoryBookStore : IBookStore
  {
    // the store is a singleton, so parallel requests use it at the same time
    private readonly ConcurrentDictionary<int, Book> _books = new();
    private int _lastId;

    public Task<Book> AddBook(CreateBookRequest request)
    {
      var book = new Book {
        Id = Interlocked.Increment(ref _lastId),
        Title = request.Title,
        Author = request.Author,
        Summary = request.Summary,
        Type = request.Type,
      };
      _books[book.Id] = book;
      return Task.FromResult(book);
    }

    public Task<Book> GetBook(int id)
    {
      return Task.FromResult(_books.GetValueOrDefault(id));
    }

    public Task<IEnumerable<Book>> GetBooks()
    {
      return Task.FromResult<IEnumerable<Book>>(_books.Values.OrderBy(b => b.Id).ToList());
    }
  }
}

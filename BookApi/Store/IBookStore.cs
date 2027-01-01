using BookApi.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace BookApi.Store
{
  public interface IBookStore
  {
    /// <summary>
    /// Stores the book with a new id
    /// </summary>
    /// <returns>The stored book, including the id</returns>
    Task<Book> AddBook(CreateBookRequest request);
    Task<IEnumerable<Book>> GetBooks();
    Task<Book> GetBook(int id);
  }
}

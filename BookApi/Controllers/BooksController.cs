using BookApi.Models;
using BookApi.OpenApi;
using BookApi.Store;
using BookStats.Client;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace BookApi.Controllers
{
  [ApiController]
  [Route("[controller]")]
  [Consumes(contentType: ContentTypes.APPLICATION_JSON)]
  [Produces(contentType: ContentTypes.APPLICATION_JSON)]
  public class BooksController : ControllerBase
  {
    private IBookStore _bookStore;
    private IBookStatsClient _bookStats;

    private readonly ILogger<BooksController> _logger;

    public BooksController(IBookStore bookStore, IBookStatsClient bookStats, ILogger<BooksController> logger)
    {
      _bookStore = bookStore;
      _bookStats = bookStats;
      _logger = logger;
    }

    /// <summary>
    /// Get the list of all books
    /// </summary>
    /// <returns></returns>
    // Not for production: this returns all books at once. Better: add paging with a maximum page size.
    // See https://learn.microsoft.com/azure/architecture/best-practices/api-design
    [HttpGet(Name = "GetAllBooks")]
    public async Task<IEnumerable<Book>> Get()
    {
      return await _bookStore.GetBooks();
    }

    [HttpGet("{bookId:int}", Name = "GetBook")]
    [ProducesResponseType(typeof(BookWithStats), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Get(int bookId, CancellationToken cancellationToken)
    {
      var book = await _bookStore.GetBook(bookId);
      if (book == null) return NotFound();

      BookStats.Client.BookStats stats = null;
      try
      {
        stats = await _bookStats.GetBookStatsAsync(bookId, cancellationToken);
      }
      // Not for production: this also hides programming errors. Better: only catch the errors which are expected
      // when the service is not available, for example ApiException and HttpRequestException.
      // See https://learn.microsoft.com/dotnet/standard/exceptions/best-practices-for-exceptions
      catch (Exception ex) when (!cancellationToken.IsCancellationRequested)
      {
        _logger.LogWarning(ex, "Could not get the stats for book {BookId}", bookId);
      }

      return Ok(new BookWithStats {
        Id = book.Id,
        Author = book.Author,
        Title = book.Title,
        Summary = book.Summary,
        Type = book.Type,
        CopiesSold = stats?.CopiesSold,
      });
    }

    // Not for production: a REST API should return 201 (Created) with the URL of the new book in the Location header,
    // for example with CreatedAtAction(). See https://learn.microsoft.com/azure/architecture/best-practices/api-design
    [HttpPost(Name = "StoreBook")]
    [ProducesResponseType(typeof(Book), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> StoreBook(CreateBookRequest request)
    {
      if (request == null) return BadRequest();

      var book = await _bookStore.AddBook(request);

      return Ok(book);
    }
  }
}

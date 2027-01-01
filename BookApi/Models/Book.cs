using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace BookApi.Models
{
  // The attribute applies to the API and to the OpenAPI document. With AddControllers().AddJsonOptions(...)
  // the API would use strings, but the document would still describe the enum as integer.
  [JsonConverter(typeof(JsonStringEnumConverter<Type>))]
  public enum Type
  {
    Hardcover,
    Paperback,
    eBook
  }

  /// <summary>
  /// The book to create. It has no id, because the API creates it.
  /// </summary>
  public class CreateBookRequest
  {
    [Required]
    public string Title { get; init; }

    [Required]
    public string Author { get; init; }

    public string Summary { get; init; }

    [Required]
    public Type Type { get; init; }
  }

  public class Book
  {
    [Required]
    public int Id { get; init; }
    [Required]
    public string Title { get; init; }

    [Required]
    public string Author { get; init; }

    public string Summary { get; init; }

    [Required]
    public Type Type { get; init; }
  }

  public class BookWithStats
  {
    [Required]
    public int Id { get; init; }
    [Required]
    public string Title { get; init; }

    [Required]
    public string Author { get; init; }

    public string Summary { get; init; }

    [Required]
    public Type Type { get; init; }

    public int? CopiesSold { get; init; }
  }
}

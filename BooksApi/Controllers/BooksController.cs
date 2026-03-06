using BooksApi.Models;
using Microsoft.AspNetCore.Mvc;

namespace BooksApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BooksController : ControllerBase
    {
        private static List<Book> _books = new List<Book>
        {
            new Book { Id = 1, Title = "1984", Author = "George Orwell", Year = 1949 },
            new Book { Id = 2, Title = "The Hobbit", Author = "J.R.R. Tolkien", Year = 1937 },
            new Book { Id = 3, Title = "Kobzar", Author = "T. Shevchenko", Year = 1840 }
        };

        [HttpGet]
        public IActionResult GetAll() => Ok(_books);

        [HttpGet("{id:int}")]
        public IActionResult GetById(int id)
        {
            var book = _books.FirstOrDefault(b => b.Id == id);
            return book == null ? NotFound("Book not found") : Ok(book);
        }

        [HttpGet("search")]
        public IActionResult Search([FromQuery] string? title, [FromQuery] string? author)
        {
            if (string.IsNullOrEmpty(title)) return BadRequest("Title is required!");

            var query = _books.Where(b => b.Title.Contains(title, StringComparison.OrdinalIgnoreCase));
            if (!string.IsNullOrEmpty(author))
                query = query.Where(b => b.Author.Contains(author, StringComparison.OrdinalIgnoreCase));

            return Ok(query.ToList());
        }

        [HttpPost]
        public IActionResult Create([FromBody] Book newBook)
        {
            if (string.IsNullOrEmpty(newBook.Title) || newBook.Year < 1800)
                return BadRequest("Invalid data");

            newBook.Id = _books.Max(b => b.Id) + 1;
            _books.Add(newBook);
            return CreatedAtAction(nameof(GetById), new { id = newBook.Id }, newBook);
        }

        [HttpPut("{id:int}")]
        public IActionResult Update(int id, [FromBody] Book updatedBook)
        {
            var book = _books.FirstOrDefault(b => b.Id == id);
            if (book == null) return NotFound("Книгу не знайдено");

            if (string.IsNullOrWhiteSpace(updatedBook.Title) || string.IsNullOrWhiteSpace(updatedBook.Author) || updatedBook.Year < 1800)
            {
                return BadRequest("Назва та автор обов'язкові, рік має бути >= 1800.");
            }

            book.Title = updatedBook.Title;
            book.Author = updatedBook.Author;
            book.Year = updatedBook.Year;

            return Ok(book);
        }

        [HttpDelete("{id:int}")]
        public IActionResult Delete(int id)
        {
            var book = _books.FirstOrDefault(b => b.Id == id);
            if (book == null) return NotFound();
            _books.Remove(book);
            return NoContent();
        }

    }
}
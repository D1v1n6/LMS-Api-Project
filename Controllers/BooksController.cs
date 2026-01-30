using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using LibraryManagementSystem.Data;
using LibraryManagementSystem.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagementSystem.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BooksController : ControllerBase
    {
        private readonly HttpClient _httpClient;
        private readonly LibraryDbContext _context;

        public BooksController(LibraryDbContext context, HttpClient httpClient)
        {
            _context = context;
            _httpClient = httpClient;
        }

        // Returns all books (Admin & User)
        [HttpGet]
        [Authorize(Roles = "Admin,User")]
        public async Task<IActionResult> GetAll() {
            return Ok(await _context.Books.ToListAsync());
        }


        // Adds a new book (Admin only)
        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Add([FromBody] Book book)
        {
            _context.Books.Add(book);
            await _context.SaveChangesAsync();
            return Ok(book);
        }


        // Deletes a book by ID (Admin only)
        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var book = await _context.Books.FindAsync(id);
            if (book == null) return NotFound();
            _context.Books.Remove(book);
            await _context.SaveChangesAsync();
            return NoContent();
        }

        // Groups books by author using LINQ
        [HttpGet("group-by-author")]
        [Authorize]
        public IActionResult GroupByAuthor()
        {
            var result = _context.Books
                .GroupBy(b => b.Author)
                .Select(g => new
                {
                    Author = g.Key,
                    Books = g.ToList()
                });

            return Ok(result);
        }


        // Retrieves top 3 most borrowed books
        [HttpGet("top-borrowed")]
        [Authorize]
        public IActionResult TopBorrowed()
        {
            var books = _context.Books
                .OrderByDescending(b => b.TimesBorrowed)
                .Take(3)
                .ToList();

            return Ok(books);
        }


        // Calls a real external API using HttpClient
        [HttpGet("external-api/{id}")]
        [Authorize]
        public async Task<IActionResult> GetBookFromRealExternalApi(int id)
        {
            // Example public test API (JSON Placeholder)
            var externalApiUrl = $"https://jsonplaceholder.typicode.com/posts/{id}";

            try
            {
                // Make async HTTP GET request
                var response = await _httpClient.GetAsync(externalApiUrl);

                if (!response.IsSuccessStatusCode)
                    return StatusCode((int)response.StatusCode, 
                        "Failed to fetch data from external API.");

                // Read response body as string
                var externalData = await response.Content.ReadAsStringAsync();

                // Return external API response directly
                return Ok(new
                {
                    Source = "External API",
                    ExternalApiResponse = externalData
                });
            }
            catch (HttpRequestException ex)
            {
                return StatusCode(500, $"External API error: {ex.Message}");
            }
        }


    }
}
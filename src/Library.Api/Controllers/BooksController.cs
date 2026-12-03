using System.ComponentModel.DataAnnotations;
using Library.Api.Clients;
using Library.Api.Models.Responses;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Library.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BooksController : ControllerBase
    {
        private readonly ILibraryAnalyticsClient _analyticsClient;

        public BooksController(ILibraryAnalyticsClient analyticsClient)
        {
            _analyticsClient = analyticsClient;
        }

        [HttpGet("most-borrowed")]
        public async Task<ActionResult<IReadOnlyList<MostBorrowedBookResponse>>> GetMostBorrowedBooks([FromQuery, Range(1, 100)] int limit = 10, CancellationToken cancellationToken = default)
        {
            var result = await _analyticsClient.GetMostBorrowedBooksAsync(limit, cancellationToken);

            var response = result.Books.Select(x =>
                new MostBorrowedBookResponse
                {
                    BookId = x.BookId,
                    Title = x.Title,
                    Author = x.Author,
                    BorrowCount = x.BorrowCount
                }).ToList();

            return Ok(response);
        }

        [HttpGet("{bookId:int}/related-books")]
        public async Task<ActionResult<IReadOnlyList<RelatedBookResponse>>> GetRelatedBooks([FromRoute, Range(1, int.MaxValue)] int bookId, [FromQuery, Range(1, 100)] int limit = 10, CancellationToken cancellationToken = default)
        {
            var result = await _analyticsClient.GetRelatedBooksAsync(bookId, limit, cancellationToken);

            var response = result.Books.Select(x =>
                new RelatedBookResponse
                {
                    BookId = x.BookId,
                    Title = x.Title,
                    Author = x.Author,
                    SharedBorrowerCount = x.SharedBorrowerCount
                }).ToList();

            return Ok(response);
        }
    }
}

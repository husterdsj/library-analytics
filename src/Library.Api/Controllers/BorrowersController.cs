using System.ComponentModel.DataAnnotations;
using Library.Api.Clients;
using Library.Api.Models.Requests;
using Library.Api.Models.Responses;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Library.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BorrowersController : ControllerBase
    {
        private readonly ILibraryAnalyticsClient _analyticsClient;

        public BorrowersController(ILibraryAnalyticsClient analyticsClient)
        {
            _analyticsClient = analyticsClient;
        }

        [HttpGet("most-active")]
        public Task<ActionResult<IReadOnlyList<MostActiveBorrowerResponse>>> GetMostActiveBorrowers([FromQuery] MostActiveBorrowersRequest request, CancellationToken cancellationToken)
        {
            return GetMostActiveBorrowersInternalAsync(request, cancellationToken);
        }

        [AcceptVerbs("QUERY", Route = "most-active")]
        public Task<ActionResult<IReadOnlyList<MostActiveBorrowerResponse>>> QueryMostActiveBorrowers([FromBody] MostActiveBorrowersRequest request, CancellationToken cancellationToken)
        {
            return GetMostActiveBorrowersInternalAsync(request, cancellationToken);
        }

        [HttpGet("{borrowerId:int}/reading-pace")]
        public async Task<ActionResult<ReadingPaceResponse>> GetReadingPace([FromRoute, Range(1, int.MaxValue)] int borrowerId, CancellationToken cancellationToken)
        {
            var result = await _analyticsClient.GetReadingPaceAsync(borrowerId, cancellationToken);

            var response = new ReadingPaceResponse
            {
                BorrowerId = result.BorrowerId,

                PagesPerDay = result.HasPagesPerDay
                    ? result.PagesPerDay
                    : null,

                CompletedLendingCount = result.CompletedLendingCount,
                TotalPages = result.TotalPages,
                TotalReadingDays = result.TotalReadingDays
            };

            return Ok(response);
        }

        private async Task<ActionResult<IReadOnlyList<MostActiveBorrowerResponse>>> GetMostActiveBorrowersInternalAsync(MostActiveBorrowersRequest request, CancellationToken cancellationToken)
        {
            if (request.From is not { } from || request.To is not { } to)
            {
                ModelState.AddModelError(
                    "DateRange",
                    "Both From and To dates are required.");

                return ValidationProblem(ModelState);
            }

            if (from > to)
            {
                ModelState.AddModelError(nameof(request.To), "The end date must not precede the start date.");

                return ValidationProblem(ModelState);
            }

            if (to == DateOnly.MaxValue)
            {
                ModelState.AddModelError(nameof(request.To), "The end date exceeds the supported date range.");

                return ValidationProblem(ModelState);
            }

            var fromInclusive = from.ToDateTime(
                TimeOnly.MinValue,
                DateTimeKind.Utc);

            var toExclusive = to.AddDays(1).ToDateTime(
                TimeOnly.MinValue,
                DateTimeKind.Utc);

            var result = await _analyticsClient
                .GetMostActiveBorrowersAsync(
                    fromInclusive,
                    toExclusive,
                    request.Limit,
                    cancellationToken);

            var response = result.Borrowers.Select(x =>
                new MostActiveBorrowerResponse
                {
                    BorrowerId = x.BorrowerId,
                    Name = x.Name,
                    BorrowCount = x.BorrowCount
                }).ToList();

            return Ok(response);
        }
    }
}

using FastEndpoints;
using Microsoft.EntityFrameworkCore;
using RssAggregator.Database;

namespace RssAggregator.Features;

public class GetAllFeedsEndpoint(Context context): EndpointWithoutRequest<GetFeedsResponse>
{
    public override void Configure()
    {
        Get("api/feeds");
    }

    public override async Task<GetFeedsResponse> ExecuteAsync(CancellationToken ct)
    {
        var dtos  = await context.Feeds
            .Select(s => new FeedDto( s.Id, s.Name))
            .ToListAsync(cancellationToken: ct);

        return new GetFeedsResponse(dtos);
    }
}

public record GetFeedsResponse(List<FeedDto> Feeds);

public record FeedDto(Guid Id, string Name);
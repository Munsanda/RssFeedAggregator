using FastEndpoints;
using Microsoft.EntityFrameworkCore;
using RssAggregator.Database;

namespace RssAggregator.Features;

public class GetUserFeedsEndpoint(Context context) : Endpoint<GetUserFeedsRequest, GetUserFeedsResponse>
{
    public override void Configure()
    {
        Post("api/feeds/me");
    }

    public override async Task<GetUserFeedsResponse> ExecuteAsync(GetUserFeedsRequest req, CancellationToken ct)
    {
        var currentUser = User.ToTokenUser();

        var feed = await context.Feeds.Where(feed => feed.Subscriptions
            .Any(sub => sub.UserId == currentUser.Id))
            .Select(feed => new FeedDto(currentUser.Id, currentUser.Email))
            .ToListAsync(cancellationToken: ct);
        
        return new GetUserFeedsResponse(feed);
    }

}

public record GetUserFeedsRequest(Guid UserId);

public record GetUserFeedsResponse(List<FeedDto> Feeds);
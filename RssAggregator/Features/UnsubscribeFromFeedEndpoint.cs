using FastEndpoints;
using Microsoft.EntityFrameworkCore;
using RssAggregator.Database;

namespace RssAggregator.Features;

public class UnsubscribeFromFeedEndpoint(Context context):Endpoint<UnsubScribeToFeedRequest>
{
    public override void Configure()
    {
        Post("api/feeds/unsubscribe");
    }

    public override async Task HandleAsync(UnsubScribeToFeedRequest req, CancellationToken ct)
    {
        var user = User.ToTokenUser();

        await context.Subscriptions.Where(s => s.FeedId == req.FeedId && s.UserId == user.Id)
            .ExecuteDeleteAsync(cancellationToken: ct);
    }
}

public record UnsubScribeToFeedRequest(Guid FeedId);


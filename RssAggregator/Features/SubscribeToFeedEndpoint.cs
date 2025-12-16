using System.Security.Claims;
using FastEndpoints;
using Microsoft.IdentityModel.JsonWebTokens;
using RssAggregator.Database;

namespace RssAggregator.Features;

public class SubscribeToFeedEndpoint(Context context):Endpoint<SubScribeToFeedRequest>
{
    public override void Configure()
    {
        Post("api/feeds/subscribe");
    }

    public override async Task HandleAsync(SubScribeToFeedRequest req, CancellationToken ct)
    {
        var user = User.ToTokenUser();

        
        var newSub = new Subscription(){ FeedId = req.FeedId, UserId = user.Id };
        await context.Subscriptions.AddAsync(newSub, ct);
        await  context.SaveChangesAsync(ct);
    }
}

public record SubScribeToFeedRequest(Guid FeedId);
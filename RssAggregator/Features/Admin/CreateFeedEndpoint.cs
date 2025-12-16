using FastEndpoints;
using RssAggregator.Database;

namespace RssAggregator.Features.Admin;

public class CreateFeedEndpoint(Context context): Endpoint<CreateFeedRequest>
{
    public override void Configure()
    {
        Post("/admin/feeds");
        //AllowAnonymous();
        Roles("Admin");
    }

    public override async Task HandleAsync(CreateFeedRequest req, CancellationToken ct)
    {
        var newFeed = new Feed()
        {
            Name = req.Name,
            Url = req.Url
        };
        context.Feeds.Add(newFeed);
        await context.SaveChangesAsync(ct);
    }
}

public record CreateFeedRequest(string Name, string Url);
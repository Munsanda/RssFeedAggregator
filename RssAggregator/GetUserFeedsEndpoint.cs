using FastEndpoints;
using RssAggregator.Database;

namespace RssAggregator;

public class GetUserFeedsEndpoint(Context context) : Endpoint<GetUserFeedsRequest, GetUserFeedsResponse>
{
    public override void Configure()
    {
        Post("GetUserFeeds");
    }

    public override async Task<GetUserFeedsResponse> ExecuteAsync(GetUserFeedsRequest req, CancellationToken ct)
    {
       
        return new GetUserFeedsResponse();
    }

}

public record GetUserFeedsRequest(); 

public record GetUserFeedsResponse();
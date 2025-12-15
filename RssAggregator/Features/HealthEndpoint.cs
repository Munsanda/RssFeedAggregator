using FastEndpoints;

namespace RssAggregator.Features;

public class HealthEndpoint: Endpoint<HealthReq, HealthRes>
{
    public override void Configure()
    {
        Get("api/healthz");
        // AllowAnonymous();
    }

    public override async Task<HealthRes> ExecuteAsync(HealthReq req, CancellationToken ct)
    {
        return new HealthRes()
        {
            AllCaps = req.Check.ToUpper(),
        };
    }
}

public record HealthRes
{
    public string AllCaps{get;set;}
}

public record HealthReq
{
    public string Check  {get;set;}
}
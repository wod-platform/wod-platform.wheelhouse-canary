using WheelhouseCanary.Application.Pings.Models;
using WoD.Sdk.Beta.Be.Mediator.Cqrs;
using WoD.Sdk.Beta.Be.Mediator.Result;

namespace WheelhouseCanary.Application.Pings.Queries;

/// <summary>Represents a query for the latest pings, newest first.</summary>
public sealed record PingListQuery : IQuery<AppResult<IReadOnlyList<PingDto>>>
{
    /// <summary>Holds how many pings the query returns.</summary>
    public const int Count = 20;
}

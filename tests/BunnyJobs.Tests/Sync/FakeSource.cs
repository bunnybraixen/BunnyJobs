using BunnyJobs.Core.Jobs;
using BunnyJobs.Core.Sources;

namespace BunnyJobs.Tests.Sync;

/// <summary>Fuente de prueba: publica las ofertas indicadas o falla.</summary>
public class FakeSource(string name) : IJobSource
{
    public string Name => name;
    public List<string> PublishedIds { get; set; } = [];
    public string Title { get; set; } = "Cargo original";
    public Exception? Error { get; set; }

    public Task<IReadOnlyList<JobOffer>> FetchAsync(CancellationToken ct)
    {
        ct.ThrowIfCancellationRequested();
        if (Error is not null)
        {
            throw Error;
        }

        return Task.FromResult<IReadOnlyList<JobOffer>>(PublishedIds.Select(id =>
        {
            var offer = TestOffers.Create(name, id);
            offer.Title = Title;
            return offer;
        }).ToList());
    }
}

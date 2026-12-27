using System.Net.Http.Json;
using System.Text.Json;
using BunnyJobs.Core.Sources;

namespace BunnyJobs.Tests.Api;

public class SourceEndpointsTests(ApiFixture api) : IClassFixture<ApiFixture>
{
    [Fact]
    public async Task Muestra_el_estado_de_cada_fuente_sin_el_detalle_del_error()
    {
        await using (var db = api.CreateDbContext())
        {
            db.Add(new SourceSync
            {
                Source = "fuente",
                Status = SyncStatus.Failed,
                StartedAt = TestOffers.Now,
                LastSucceededAt = TestOffers.Now.AddHours(-6),
                OfferCount = 10,
                Error = "Host=interno"
            });
            await db.SaveChangesAsync();
        }

        var body = await api.Client.GetStringAsync("/api/sources");

        var source = JsonSerializer.Deserialize<JsonElement>(body)[0];
        Assert.Equal("fuente", source.GetProperty("name").GetString());
        Assert.Equal("Failed", source.GetProperty("status").GetString());
        Assert.Equal(10, source.GetProperty("offerCount").GetInt32());
        Assert.Equal(TestOffers.Now.AddHours(-6), source.GetProperty("lastSucceededAt").GetDateTimeOffset());
        Assert.DoesNotContain("interno", body);
    }
}

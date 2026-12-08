using System.Net;
using System.Net.Http.Json;
using System.Text;
using Microsoft.AspNetCore.Mvc.Testing;

namespace RSSFeedReader.Api.Tests;

public sealed class SubscriptionApiTests
{
    [Fact]
    public async Task Get_returns_empty_list_for_new_api_host()
    {
        using var factory = new WebApplicationFactory<global::Program>();
        using var client = factory.CreateClient();

        using var response = await client.GetAsync("/api/subscriptions");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Empty(await ReadSubscriptionsAsync(response));
    }

    [Theory]
    [InlineData("https://example.com/feed.xml")]
    [InlineData("not-a-valid-feed-url")]
    [InlineData("  https://example.com/feed.xml  ")]
    public async Task Post_accepts_nonempty_value_and_get_returns_it(string url)
    {
        using var factory = new WebApplicationFactory<global::Program>();
        using var client = factory.CreateClient();

        using var added = await client.PostAsJsonAsync(
            "/api/subscriptions",
            new { url });
        using var listed = await client.GetAsync("/api/subscriptions");

        Assert.Equal(HttpStatusCode.OK, added.StatusCode);
        Assert.Equal(new[] { url }, await ReadSubscriptionsAsync(listed));
    }

    [Fact]
    public async Task Post_preserves_duplicate_entries_in_order()
    {
        using var factory = new WebApplicationFactory<global::Program>();
        using var client = factory.CreateClient();
        const string url = "https://example.com/feed.xml";

        using var first = await client.PostAsJsonAsync("/api/subscriptions", new { url });
        using var second = await client.PostAsJsonAsync("/api/subscriptions", new { url });
        using var listed = await client.GetAsync("/api/subscriptions");

        Assert.Equal(HttpStatusCode.OK, first.StatusCode);
        Assert.Equal(HttpStatusCode.OK, second.StatusCode);
        Assert.Equal(new[] { url, url }, await ReadSubscriptionsAsync(listed));
    }

    [Theory]
    [InlineData("")]
    [InlineData("{}")]
    [InlineData("{\"url\":null}")]
    [InlineData("{\"url\":\"\"}")]
    [InlineData("{\"url\":\"   \"}")]
    public async Task Post_rejects_missing_or_blank_value_without_changing_list(string body)
    {
        using var factory = new WebApplicationFactory<global::Program>();
        using var client = factory.CreateClient();
        using var content = new StringContent(body, Encoding.UTF8, "application/json");

        using var rejected = await client.PostAsync("/api/subscriptions", content);
        using var listed = await client.GetAsync("/api/subscriptions");

        Assert.Equal(HttpStatusCode.BadRequest, rejected.StatusCode);
        Assert.Empty(await ReadSubscriptionsAsync(listed));
    }

    [Fact]
    public async Task Subscriptions_are_empty_after_api_host_restarts()
    {
        const string url = "https://example.com/feed.xml";

        using (var firstFactory = new WebApplicationFactory<global::Program>())
        using (var firstClient = firstFactory.CreateClient())
        using (var added = await firstClient.PostAsJsonAsync("/api/subscriptions", new { url }))
        {
            Assert.Equal(HttpStatusCode.OK, added.StatusCode);
        }

        using var secondFactory = new WebApplicationFactory<global::Program>();
        using var secondClient = secondFactory.CreateClient();
        using var listed = await secondClient.GetAsync("/api/subscriptions");

        Assert.Empty(await ReadSubscriptionsAsync(listed));
    }

    private static async Task<string[]> ReadSubscriptionsAsync(HttpResponseMessage response)
    {
        return await response.Content.ReadFromJsonAsync<string[]>()
            ?? throw new InvalidOperationException("The API returned no subscription list.");
    }
}

namespace RSSFeedReader.Api.Subscriptions;

public sealed class SubscriptionStore
{
    private readonly object _sync = new();
    private readonly List<string> _subscriptions = [];

    public bool TryAdd(string? url)
    {
        if (string.IsNullOrWhiteSpace(url))
        {
            return false;
        }

        lock (_sync)
        {
            _subscriptions.Add(url);
        }

        return true;
    }

    public string[] GetAll()
    {
        lock (_sync)
        {
            return [.. _subscriptions];
        }
    }
}

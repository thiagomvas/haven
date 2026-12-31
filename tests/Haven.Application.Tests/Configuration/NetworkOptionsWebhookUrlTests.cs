using Haven.Application.Configuration;

using Shouldly;

namespace Haven.Application.Tests.Configuration;

[TestFixture]
public class NetworkOptionsWebhookUrlTests
{
    [TestCase("https://deploy.example.com", "https://deploy.example.com/webhooks/deploy/abc")]
    [TestCase("https://deploy.example.com/", "https://deploy.example.com/webhooks/deploy/abc")]
    [TestCase("deploy.example.com", "https://deploy.example.com/webhooks/deploy/abc")]
    [TestCase("http://deploy.example.com:8888", "http://deploy.example.com:8888/webhooks/deploy/abc")]
    [TestCase(null, "http://haven.example.com:8080/webhooks/deploy/abc")]
    [TestCase(" ", "http://haven.example.com:8080/webhooks/deploy/abc")]
    public void BuildWebhookUrl_PrefersWebhookBaseUrlOverDomain(string? webhookBaseUrl, string expected)
    {
        var options = new NetworkOptions { Domains = ["haven.example.com"], WebhookBaseUrl = webhookBaseUrl };

        options.BuildWebhookUrl("/webhooks/deploy/abc").ShouldBe(expected);
    }

    [Test]
    public void BuildWebhookUrl_NothingConfigured_ReturnsRelativePath()
    {
        new NetworkOptions().BuildWebhookUrl("webhooks/deploy/abc").ShouldBe("/webhooks/deploy/abc");
    }
}

using CSweet.Agent.SDK;
using CSweet.Agent.Testing;

namespace CSweet.Agent.BusinessAffairs.FormationCoordinator.Tests;

[Trait("Category", "AgentHarness")]
public sealed class ReviewTests
{
    private readonly AgentTestRuntime platform = new();
    private AgentTestHost Host() => new(new ChecklistAgent(), platform);

    [Theory]
    [InlineData("formation", "", "location")]
    [InlineData("formation", "structure=llc state=DE have=name have=location", "agent")]
    [InlineData("formation", "structure=sole state=CA have=name have=location", "permits")]
    [InlineData("formation", "structure=corporation state=WY have=name have=location have=agent", "governance")]
    [InlineData("formation", "structure=partnership state=NY have=location have=name", "governance")]
    public async Task ReviewIsBoundedAndStableAcrossRestart(string topic, string evidence, string first)
    {
        var request = new { topic, facts = evidence.Split(' ', StringSplitOptions.RemoveEmptyEntries), idempotencyKey = "review:case1" };
        var one = await Host().ExecuteCapabilityAsync(ChecklistAgent.Capability, request);
        var two = await Host().ExecuteCapabilityAsync(ChecklistAgent.Capability, request);
        Assert.True(one.Succeeded, one.Error);
        Assert.Equal(one.Value!.Value.GetRawText(), two.Value!.Value.GetRawText());
        var checks = one.Value.Value.GetProperty("checks");
        Assert.InRange(checks.GetArrayLength(), 1, 3);
        Assert.Equal(first, checks[0].GetString());
        Assert.Empty(platform.Calls);
    }

    [Fact]
    public async Task RejectsSurplusFieldsConflictsAndForeignTopics()
    {
        var topic = "formation";
        var idempotencyKey = "review:case1";
        object[] bad =
        [
            new { topic, idempotencyKey, facts = new[] { "structure=sole", "have=agent" } },
            new { topic, idempotencyKey, facts = new[] { "have=name", "have=name" } },
            new { topic, idempotencyKey, facts = new[] { "text=private description" } },
            new { topic, idempotencyKey, facts = new[] { 1 } },
            new { topic, idempotencyKey, facts = Array.Empty<string>(), sign = true },
            new { topic = "pay", idempotencyKey, facts = Array.Empty<string>() },
            new { topic, idempotencyKey = " ", facts = Array.Empty<string>() }
        ];
        foreach (var request in bad)
            Assert.False((await Host().ExecuteCapabilityAsync(ChecklistAgent.Capability, request)).Succeeded);
        Assert.False((await Host().ExecuteCapabilityAsync("wrong.v1", new { })).Succeeded);
        Assert.Empty(platform.Calls);
    }

    [Fact]
    public async Task ManifestMatchesIsolatedProvider()
    {
        var manifest = await AgentManifestLoader.LoadAsync("csweet-plugin.json", default);
        var agent = new ChecklistAgent();
        Assert.Equal(agent.AgentId, manifest.Id);
        Assert.Equal(agent.Version, manifest.Version);
        Assert.Equal(ChecklistAgent.Capability, Assert.Single(manifest.Capabilities));
        Assert.Empty(manifest.RequestedCapabilities);
        Assert.Empty(manifest.RequestedSubscriptions);
    }
}

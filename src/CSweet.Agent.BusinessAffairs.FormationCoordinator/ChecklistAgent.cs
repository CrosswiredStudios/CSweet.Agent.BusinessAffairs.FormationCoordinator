using CSweet.Agent.SDK;
using System.Text.Json;

namespace CSweet.Agent.BusinessAffairs.FormationCoordinator;

public sealed class ChecklistAgent : CSweetAgentBase
{
    public const string Capability = "business-affairs.formation-checklist.v1";
    public override string AgentId => "com.csweet.business-affairs.formation-coordinator";
    public override string Version => "0.1.0";

    protected override Task<AgentWorkResult> ExecuteCapabilityCoreAsync(AgentCapabilityRequest request,
        AgentRuntimeContext context, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        if (request.Capability != Capability)
            return Task.FromResult(AgentWorkResult.Failure("Unsupported capability."));
        var checks = ValidateAndReview(request.Arguments);
        return Task.FromResult(checks == null
            ? AgentWorkResult.Failure("Supply a supported topic and unique evidence categories only.", "review.invalid")
            : AgentWorkResult.Success(new { checks }));
    }

    private static string[]? ValidateAndReview(JsonElement input)
    {
        if (input.ValueKind != JsonValueKind.Object || input.EnumerateObject().Count() != 3 ||
            !input.TryGetProperty("idempotencyKey", out var id) || id.ValueKind != JsonValueKind.String ||
            id.GetString() is not { Length: > 0 and <= 128 } key ||
            !key.All(c => char.IsAsciiLetterOrDigit(c) || c is ':' or '_' or '-') ||
            !input.TryGetProperty("topic", out var kind) || kind.ValueKind != JsonValueKind.String ||
            !input.TryGetProperty("facts", out var list) || list.ValueKind != JsonValueKind.Array || list.GetArrayLength() > 9)
            return null;

        var topic = kind.GetString();
        string[]? categories = topic switch
        {
            "formation" => ["name", "location", "agent", "members", "directors", "shares", "partners", "permits", "tax-ids"],
            _ => null
        };
        if (categories == null) return null;
        HashSet<string> fields = [];
        HashSet<string> facts = [];
        foreach (var item in list.EnumerateArray())
        {
            if (item.ValueKind != JsonValueKind.String || item.GetString() is not { } fact || !facts.Add(fact)) return null;
            if (fact.StartsWith("have=", StringComparison.Ordinal))
            {
                if (!categories.Contains(fact[5..])) return null;
                continue;
            }
            var pair = fact.Split('=', 2);
            if (pair.Length != 2 || !fields.Add(pair[0])) return null;
            string[] allowed = pair[0] switch
            {
                "structure" => ["sole", "llc", "corporation", "partnership"],
                "state" => ["AL", "AK", "AZ", "AR", "CA", "CO", "CT", "DE", "DC", "FL", "GA", "HI", "ID", "IL", "IN", "IA", "KS", "KY", "LA", "ME", "MD", "MA", "MI", "MN", "MS", "MO", "MT", "NE", "NV", "NH", "NJ", "NM", "NY", "NC", "ND", "OH", "OK", "OR", "PA", "RI", "SC", "SD", "TN", "TX", "UT", "VT", "VA", "WA", "WV", "WI", "WY"],
                _ => []
            };
            if (!allowed.Contains(pair[1])) return null;
        }

        return Review(topic!, facts);
    }

    private static string[]? Review(string topic, HashSet<string> facts)
    {
        var structure = facts.FirstOrDefault(x => x.StartsWith("structure=", StringComparison.Ordinal));
        var evidence = structure switch
        {
            "structure=sole" => new[] { "name", "location", "permits", "tax-ids" },
            "structure=llc" => ["name", "location", "members", "agent", "permits", "tax-ids"],
            "structure=corporation" => ["name", "location", "directors", "shares", "agent", "permits", "tax-ids"],
            "structure=partnership" => ["name", "location", "partners", "permits", "tax-ids"],
            _ => ["name", "location"]
        };
        if (facts.Any(f => f.StartsWith("have=", StringComparison.Ordinal) && !evidence.Contains(f[5..]))) return null;
        List<string> checks = [];
        if (!facts.Any(f => f.StartsWith("state=", StringComparison.Ordinal)) || !facts.Contains("have=location")) checks.Add("location");
        if (!facts.Contains("have=name")) checks.Add("name");
        if (structure is "structure=llc" or "structure=corporation" && !facts.Contains("have=agent")) checks.Add("agent");
        if (evidence.Any(e => e is "members" or "directors" or "shares" or "partners" && !facts.Contains("have=" + e))) checks.Add("governance");
        if (structure != null && !facts.Contains("have=permits")) checks.Add("permits");
        if (structure != null && !facts.Contains("have=tax-ids")) checks.Add("tax-ids");
        if (checks.Count == 0) checks.Add(structure == null ? "location" : "receipt");
        return checks.Take(3).ToArray();
    }
}

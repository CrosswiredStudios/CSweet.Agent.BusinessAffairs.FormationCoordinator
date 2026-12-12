using CSweet.Agent.BusinessAffairs.FormationCoordinator;
using CSweet.Agent.SDK;
using Microsoft.Extensions.Hosting;

if (args.Contains("--self-test"))
{
    var manifest = await AgentManifestLoader.LoadAsync("csweet-plugin.json", default);
    var agent = new ChecklistAgent();
    return manifest.Id == agent.AgentId && manifest.Version == agent.Version ? 0 : 1;
}
var builder = Host.CreateApplicationBuilder(args);
builder.AddCSweetAgent<ChecklistAgent>();
await builder.Build().RunAsync();
return 0;

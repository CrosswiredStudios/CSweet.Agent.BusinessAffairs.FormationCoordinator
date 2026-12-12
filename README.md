# Formation Coordinator

Checks a US formation inventory for missing registration and organization records. This standalone C-Sweet provider accepts one bounded review at a time. It returns follow-up categories for the owner to investigate. It does not give legal advice or verify rights, compliance, deadlines or eligibility. It cannot sign or submit a filing.

## Use with Business Affairs

Install a reviewed release in the same business as the Chief Business Affairs Officer. Verify that the requesting installation has an approved binding for `business-affairs.formation-checklist.v1`. This agent has no direct chat interface. The CEO starts a checklist in the manager's private chat, requests `packet` and copies the displayed `share` command. The manager renders the returned codes and keeps the working file.

## Provider contract

`ChecklistAgent.ExecuteCapabilityCoreAsync` handles `business-affairs.formation-checklist.v1`. The [manifest](csweet-plugin.json) defines the accepted vocabulary. Topics include formation. Facts report category availability and the owner's explicit choices. Keep raw text and private records out of the request.

```json
{
  "idempotencyKey": "example-1",
  "topic": "formation",
  "facts": [
    "structure=llc",
    "state=DE",
    "have=name",
    "have=location"
  ]
}
```

The result contains only `checks`, an array of one to three distinct codes drawn from location, agent, name, governance, tax-ids, permits, receipt. For this example, the first code is `agent`. The provider rejects unknown fields, contradictory categories and unsupported topics. Repeating a review does not write anything. The platform owns provider selection, grants and idempotency.

There are no required platform grants, external connections, scheduled tasks or model calls. A different qualified provider may implement the same capability.

## Verify

Use .NET 10 with SDK and Testing 5.55.0. Run `dotnet test -c Release` and `./scripts/Test-Bundle.ps1` with PowerShell and Python 3. The script verifies the manifest, tests, release version and Linux x64 bundle under `artifacts`. Run the four-agent `CSweet.BusinessAffairsWorkflow.Tests` suite in the C-Sweet repository for the owner journey. Deploy through reviewed releases and Installed Agents.

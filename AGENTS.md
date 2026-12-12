# Formation Coordinator

Preserve the standalone .NET 10 SDK package and its least-privilege manifest. Keep `com.csweet.business-affairs.formation-coordinator` stable. Synchronize the project, implementation and manifest version before creating a matching release note. Retain old published notes.

Use public SDK callbacks and brokered capabilities. No direct network, credential or database access in the agent. Keep company facts and authority out of inference. Preserve the self-help boundary and explicit owner decisions. Never describe this software as a professional representative.

Run `dotnet test -c Release` and `./scripts/Test-Bundle.ps1` from the root. Add an AgentTestHost regression with Category=AgentHarness for each flow change. For handoffs, exercise the receiving agent with actual sender output in C-Sweet's CSweet.BusinessAffairsWorkflow.Tests. Replay identical deliveries through a fresh host with retained state. Verify the number and identity of accepted effects. Deploy only reviewed published releases through Installed Agents.

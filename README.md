# Aegis SDLC Control Tower

> **Governed Agentic Development Platform**  
> Enterprise MVP with .NET 8, Next.js 14, and AI-driven Risk Analysis.

## Features
- **GitHub Webhook Receiver**: Ingests PR events (`opened`, `synchronize`).
- **Risk Scoring Engine**: Analyzes diff size, sensitive files (Auth/Infra), and active incidents.
- **Policy Engine**: Enforces rules (e.g., "Block Critical Risk", "Require 2 Approvals").
- **Add-on Integrations**: 
  - **Incident Learning**: Boosts risk if PR touches code related to active PagerDuty/Jira incidents.
  - **AI Model Router**: Mocks PII redaction and compliant LLM routing.
  - **Premium Dashboard**: Glassmorphism UI for monitoring SDLC posture.

## Tech Stack
- **Backend**: .NET 8 (Clean Architecture: API, Domain, Application, Infrastructure, Worker)
- **Frontend**: Next.js 14 + Tailwind + Framer Motion
- **Data**: PostgreSQL + Redis (via Docker Compose)
- **Infrastructure**: Docker Compose for full local orchestration.

## Getting Started

### Prerequisites
- Docker & Docker Compose
- `curl` (for demo script)

### Run the Demo
We have provided a one-click demo script to stand up the stack, seed data, and simulate a GitHub PR event.

```bash
./demo.sh
```

1. **Dashboard**: Open [http://localhost:3000](http://localhost:3000)
   - View the "Active PRs", "Risk Heatmap", and "Processing Queue".
2. **API Swagger**: Open [http://localhost:5000/swagger](http://localhost:5000/swagger)
3. **Logs**:
   - API: `docker-compose logs -f aegis-api`
   - Worker: `docker-compose logs -f aegis-worker`

### Manual Webhook Simulation
You can manually trigger a PR processing event:

```bash
curl -X POST http://localhost:5000/webhook/github \
  -H "Content-Type: application/json" \
  -H "X-GitHub-Event: pull_request" \
  -d '{
  "action": "opened",
  "pull_request": {
    "node_id": "PR_TEST_001",
    "number": 101,
    "title": "feat: Critical Auth Change",
    "user": { "login": "attacker" },
    "head": { "ref": "hack/auth-bypass" },
    "base": { "ref": "main" }
  }
}'
```
This PR should trigger a **Critical Risk** due to "Auth" keywords and potentially fail policies.

## Project Structure
- `src/Aegis.Domain`: Core Entities (PR, Policy, Incident)
- `src/Aegis.Application`: Business Logic (RiskService, PolicyEngine)
- `src/Aegis.Infrastructure`: EF Core, Redis, External Adapters
- `src/Aegis.Api`: Webhook Endpoints
- `src/Aegis.Worker`: Background Job Processing
- `src/aegis-web`: Next.js Frontend

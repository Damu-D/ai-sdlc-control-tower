# Aegis — SDLC Control Tower

A GitHub PR risk scoring and policy enforcement system, built on .NET 8 Clean Architecture.

---

## Overview

Aegis sits between your GitHub repository and your engineering workflow. When a pull request is opened or updated, Aegis receives the event, analyzes the changes, scores the risk, applies your defined policies, and posts the result back to GitHub as a Check Run — blocking or approving the PR automatically.

The system is built on the idea that not all pull requests carry equal risk. A two-line documentation fix and an auth system refactor should not go through the same review process. Aegis makes that distinction programmatic.

---

## What It Does

**Risk Scoring**
Each PR receives a score from 0 to 100 based on:
- Diff size (lines changed)
- Sensitive file categories touched (authentication, infrastructure, configuration)
- Active incident context — if an ongoing incident is linked to code modules the PR touches, the score increases

**Policy Engine**
Policies are deterministic rules evaluated against the risk score. Examples: "Block if risk > 80", "Require 2 approvals if risk > 50", "Warn if touching Auth files". Results are enforced by posting a GitHub Check Run directly to the PR via Octokit.

**Background Processing**
Webhook events are pushed onto a Redis queue. A separate Worker service processes jobs asynchronously with exponential backoff and retry logic, keeping event ingestion decoupled from analysis.

**Real-Time Dashboard**
A Next.js frontend shows active PRs, risk scores, processing queue status, and a risk heatmap. The dashboard updates live via SignalR (WebSockets) without page reloads.

---

## Architecture

Five .NET projects plus a Next.js frontend, following Clean Architecture:

```
src/
  Aegis.Domain/          Core entities — PR, Policy, Incident, ScanResult
  Aegis.Application/     Business logic — RiskService, PolicyEngineService
  Aegis.Infrastructure/  EF Core repositories, Redis queue, GitHub client (Octokit)
  Aegis.Api/             Webhook endpoints, SignalR hub, Swagger
  Aegis.Worker/          Background job processor with retry and backoff
  aegis-web/             Next.js 14 dashboard
```

Each layer depends only on the layer below it. Infrastructure details (database, queue, external APIs) are defined as interfaces in Application and implemented in Infrastructure.

---

## Tech Stack

| Component | Technology |
|---|---|
| Backend | .NET 8 (C#) |
| Frontend | Next.js 14, Tailwind CSS, Framer Motion |
| Database | PostgreSQL (via EF Core) |
| Queue | Redis |
| Real-time | SignalR |
| GitHub integration | Octokit |
| Orchestration | Docker Compose |
| Deployment target | Azure Container Apps |

---

## Getting Started

**Prerequisites:** Docker and Docker Compose.

```bash
./demo.sh
```

This script builds all images, seeds the database, and sends a simulated PR webhook event.

- Dashboard: [http://localhost:3000](http://localhost:3000)
- API (Swagger): [http://localhost:5000/swagger](http://localhost:5000/swagger)
- Logs: `docker-compose logs -f aegis-api`

**Manual webhook test:**

```bash
curl -X POST http://localhost:5000/webhook/github \
  -H "Content-Type: application/json" \
  -H "X-GitHub-Event: pull_request" \
  -d '{
    "action": "opened",
    "pull_request": {
      "node_id": "PR_001",
      "number": 101,
      "title": "refactor: critical auth changes",
      "user": { "login": "dev" },
      "head": { "ref": "fix/auth-flow" },
      "base": { "ref": "main" }
    }
  }'
```

This PR will score as Critical Risk due to the "auth" keyword match in the title.

---

## Current Status

Codebase is complete. All features described above are implemented and committed. The project requires Docker with approximately 15–20 GB of free disk space to build and run locally. It is ready to deploy to any container platform without modification.

---

## Future Improvements

- Connect to a live GitHub App (webhook URL pointing to a deployed instance)
- Expand the risk model with test coverage percentage and PR age signals
- Add a policy editor UI in the dashboard
- Per-repository policy configuration

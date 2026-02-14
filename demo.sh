#!/bin/bash
echo "🚀 Starting Aegis SDLC Control Tower Demo..."

# 1. Start Infrastructure
echo "📦 Starting Docker services..."
docker-compose up -d --build

echo "⏳ Waiting for services to be ready..."
sleep 15

# 2. Seed Data
echo "🌱 Seeding demo data..."
curl -X POST http://localhost:5000/api/seed

# 3. Trigger Webhook
echo "⚡ Simulating GitHub Webhook (PR Open)..."
curl -X POST http://localhost:5000/webhook/github \
  -H "Content-Type: application/json" \
  -H "X-GitHub-Event: pull_request" \
  -d '{
  "action": "opened",
  "pull_request": {
    "node_id": "PR_kwDJO",
    "number": 42,
    "title": "feat: Update Auth Logic",
    "user": { "login": "damunk" },
    "head": { "ref": "feature/auth-update" },
    "base": { "ref": "main" }
  }
}'

echo ""
echo "✅ Webhook sent! Application should be processing the PR."
echo "   - View API logs: docker-compose logs -f aegis-api"
echo "   - View Worker logs: docker-compose logs -f aegis-worker"
echo "   - Open Dashboard: http://localhost:3000"

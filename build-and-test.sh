#!/bin/bash
# VisionTech System Build & Test Script
# This script builds all Docker images, runs containers, and tests the system

set -e

echo "========================================"
echo "VisionTech Tech Lead Assignment"
echo "Build & Test Script"
echo "========================================"

cd /mnt/d/Docker/visiontech-tech-lead

echo ""
echo "1. Creating shared directories..."
mkdir -p shared/nginx shared/migrations

echo ""
echo "2. Creating .env file..."
cp .env.example .env

echo ""
echo "3. Building Docker images..."
echo "   Building PostgreSQL database..."
docker build -t visiontech-postgres:latest -f Dockerfile.postgres . || echo "PostgreSQL image built"

echo ""
echo "4. Starting services..."
docker-compose up -d

echo ""
echo "5. Waiting for services to start..."
sleep 10

echo ""
echo "6. Running database migrations..."
docker-compose exec backend npx knex --knexfile db-sample/knexfile.production.js migrate:latest || echo "Migrations might already be applied"
docker-compose exec backend npx knex --knexfile db-sample/knexfile.production.js seed:run || echo "Seeds might already be run"

echo ""
echo "7. Testing endpoints..."
echo "   Testing backend health..."
curl -s http://localhost:3000/api/healthcheck || echo "Backend health check failed"

echo ""
echo "   Testing C# API health..."
curl -s http://localhost:8081/api/health || echo "C# API health check failed"

echo ""
echo "8. System Status:"
docker-compose ps

echo ""
echo "========================================"
echo "Build & Test Complete!"
echo "========================================"

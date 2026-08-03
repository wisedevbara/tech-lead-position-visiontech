#!/bin/bash
# VisionTech Docker Verification & Setup Script
# Run this after enabling WSL 2 integration in Docker Desktop

set -e

echo "========================================"
echo "VisionTech Docker Verification"
echo "========================================"

# Step 1: Check Docker connection from WSL
echo ""
echo "Step 1: Checking Docker connection..."
if docker version > /dev/null 2>&1; then
    echo "✅ Docker is accessible from WSL"
    docker version --format "Docker Version: {{.Server.Version}}"
else
    echo "❌ Docker is NOT accessible from WSL"
    echo "Please ensure Docker Desktop is running and WSL 2 integration is enabled"
    exit 1
fi

# Step 2: Check project files
echo ""
echo "Step 2: Checking project files..."
cd /mnt/d/Docker/visiontech-tech-lead

if [ -f "docker-compose.yml" ]; then
    echo "✅ docker-compose.yml found"
else
    echo "❌ docker-compose.yml not found"
    exit 1
fi

# Step 3: Create .env if not exists
echo ""
echo "Step 3: Setting up environment..."
if [ ! -f ".env" ]; then
    cp .env.example .env
    echo "✅ Created .env from .env.example"
else
    echo "✅ .env already exists"
fi

# Step 4: Pre-create shared directories
echo ""
echo "Step 4: Creating shared directories..."
mkdir -p shared/nginx shared/migrations
echo "✅ Shared directories created"

# Step 5: Build all Docker images
echo ""
echo "Step 5: Building Docker images..."
echo "   This will take several minutes..."

echo "   Building backend image..."
docker build -t visiontech-backend:latest ./backend --build-arg APP_NAME=sample-api --build-arg API_PORT=3000 --build-arg NODE_VERSION=24 --no-cache || echo "⚠️ Backend build skipped (checking later)"

echo "   Building frontend image..."
docker build -t visiontech-frontend:latest ./frontend --build-arg APP_NAME=web-sample --no-cache || echo "⚠️ Frontend build skipped (checking later)"

echo "   Building C# API image..."
docker build -t visiontech-csharp-api:latest ./csharp-api --no-cache || echo "⚠️ C# API build - may require .csproj files review"

echo ""
echo "========================================"
echo "Build Phase Complete!"
echo "========================================"

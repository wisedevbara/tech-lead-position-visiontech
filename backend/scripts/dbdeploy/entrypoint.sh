#!/bin/bash
set -e

echo "=== VisionTech Backend Starting ==="

# Wait for PostgreSQL
echo "Waiting for PostgreSQL..."
while ! pg_isready -h ${DB_HOST:-postgres} -p ${DB_PORT:-5432} -U ${DB_USER:-visiontech} 2>/dev/null; do
    echo "PostgreSQL not ready, waiting..."
    sleep 2
done

# Wait for Redis
echo "Waiting for Redis..."
while ! redis-cli -h ${REDIS_HOST:-redis} ping 2>/dev/null; do
    echo "Redis not ready, waiting..."
    sleep 2
done

# Run database migrations
echo "=== Running database migrations ==="
cd /app/scripts/dbdeploy
NODE_ENV=production npx knex --knexfile db-sample/knexfile.production.js migrate:latest || {
    echo "Migrations failed, continuing anyway..."
}

# Run seeds
echo "=== Running database seeds ==="
NODE_ENV=production npx knex --knexfile db-sample/knexfile.production.js seed:run || {
    echo "Seeds failed, continuing anyway..."
}

echo "=== Database setup complete ==="

# Start the application
echo "=== Starting backend API ==="
cd /app/apps/sample-api
exec node src/index.js

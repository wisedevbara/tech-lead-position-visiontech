#!/bin/bash
# Database initialization script for VisionTech Backend
# This script sets up PostgreSQL with all migrations and seeds

set -e

echo "=== VisionTech Database Initialization ==="
echo "Host: $DB_HOST"
echo "Database: $DB_NAME"

# Wait for PostgreSQL to be ready
until pg_isready -h $DB_HOST -p $DB_PORT -U $DB_USER; do
    echo "Waiting for PostgreSQL to be ready..."
    sleep 2
done

# Create database if not exists
psql -h $DB_HOST -p $DB_PORT -U $DB_USER -tc "SELECT 1 FROM pg_database WHERE datname = '$DB_NAME'" | grep -q 1 || \
    psql -h $DB_HOST -p $DB_PORT -U $DB_USER -c "CREATE DATABASE $DB_NAME"

# Run migrations
echo "=== Running migrations ==="
npx knex --knexfile /migrations/knexfile.production.js migrate:latest

# Run seeds
echo "=== Running seeds ==="
npx knex --knexfile /migrations/knexfile.production.js seed:run

echo "=== Database initialization complete ==="

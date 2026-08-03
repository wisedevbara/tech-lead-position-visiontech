import { loadEnvFile } from 'node:process';
import { fileURLToPath } from 'node:url';
import path from 'node:path';

try {
  loadEnvFile('./.env');
} catch {
  // .env is optional — env vars are provided by docker-compose
}

const __dirname = path.dirname(fileURLToPath(import.meta.url));

/**
 * @type { Object.<string, import("knex").Knex.Config> }
 */
const config = {
  development: {
    client: 'pg',
    connection: process.env.DB_CONNECTION_STRING || {
      host: 'localhost',
      port: 5432,
      database: 'visiontech_db',
      user: 'visiontech',
      password: 'visiontech123',
    },
    pool: { min: 2, max: 10 },
    migrations: {
      tableName: 'knex_migrations',
      directory: path.join(__dirname, 'migrations'),
    },
    seeds: {
      directory: path.join(__dirname, 'seeds'),
    },
  },

  production: {
    client: 'pg',
    connection: process.env.DB_CONNECTION_STRING || {
      host: process.env.DB_HOST || 'postgres',
      port: parseInt(process.env.DB_PORT || '5432'),
      database: process.env.DB_NAME || 'visiontech_db',
      user: process.env.DB_USER || 'visiontech',
      password: process.env.DB_PASSWORD || 'visiontech123',
    },
    pool: { min: 2, max: 10 },
    migrations: {
      tableName: 'knex_migrations',
      directory: path.join(__dirname, 'migrations'),
    },
    seeds: {
      directory: path.join(__dirname, 'seeds'),
    },
  },
};

export default config;

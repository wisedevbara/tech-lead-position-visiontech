-- VisionTech C# API tables (EF Core model, snake_case, no migrations in repo)
CREATE TABLE IF NOT EXISTS app_users (
    id uuid PRIMARY KEY,
    username varchar(50) NOT NULL,
    email varchar(255) NOT NULL,
    first_name varchar(100),
    last_name varchar(100),
    avatar_url varchar(500),
    status text NOT NULL DEFAULT 'Active',
    created_at timestamptz NOT NULL,
    updated_at timestamptz,
    deleted_at timestamptz
);
CREATE UNIQUE INDEX IF NOT EXISTS ix_app_users_username ON app_users (username);
CREATE UNIQUE INDEX IF NOT EXISTS ix_app_users_email ON app_users (email);

CREATE TABLE IF NOT EXISTS messages (
    id uuid PRIMARY KEY,
    user_id uuid NOT NULL,
    content text NOT NULL,
    type text NOT NULL DEFAULT 'Text',
    created_at timestamptz NOT NULL,
    updated_at timestamptz,
    reply_to_id uuid,
    CONSTRAINT fk_messages_app_users_user_id FOREIGN KEY (user_id) REFERENCES app_users (id) ON DELETE RESTRICT,
    CONSTRAINT fk_messages_messages_reply_to_id FOREIGN KEY (reply_to_id) REFERENCES messages (id) ON DELETE RESTRICT
);
CREATE INDEX IF NOT EXISTS ix_messages_created_at ON messages (created_at);
CREATE INDEX IF NOT EXISTS ix_messages_user_id ON messages (user_id);

CREATE TABLE IF NOT EXISTS websocket_connections (
    connection_id text PRIMARY KEY,
    user_id uuid NOT NULL,
    connected_at timestamptz NOT NULL,
    last_active_at timestamptz NOT NULL,
    is_connected boolean NOT NULL DEFAULT true
);

-- Seed demo user + welcome message
INSERT INTO app_users (id, username, email, status, created_at)
VALUES ('00000000-0000-0000-0000-000000000001', 'test', 'test@visiontech.local', 'Active', now())
ON CONFLICT (id) DO NOTHING;
INSERT INTO messages (id, user_id, content, type, created_at)
SELECT gen_random_uuid(), '00000000-0000-0000-0000-000000000001', 'Welcome to VisionTech!', 'System', now()
WHERE NOT EXISTS (SELECT 1 FROM messages LIMIT 1);

-- When run from docker-entrypoint-initdb.d this runs as the postgres superuser;
-- make sure the app user can read/write the new tables.
GRANT ALL PRIVILEGES ON ALL TABLES IN SCHEMA public TO visiontech;
GRANT ALL PRIVILEGES ON ALL SEQUENCES IN SCHEMA public TO visiontech;

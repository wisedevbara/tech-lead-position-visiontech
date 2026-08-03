## Digital Ocean CR
## Simpler Dockerfile for backend that avoids npm ci issues

ARG NODE_VERSION=24
ARG API_PORT=3000
ARG APP_NAME=sample-api

# ─── Stage 1: deps ────────────────────────────────────────────────────────────
FROM node:${NODE_VERSION}-alpine AS deps
ARG APP_NAME

# Install security updates and dependencies
RUN apk update && apk upgrade --no-cache && \
    apk add --no-cache bash curl

WORKDIR /app

# Copy workspace manifests first for better layer caching
COPY package.json ./
COPY apps/${APP_NAME}/package.json ./apps/${APP_NAME}/
COPY common/compiled/node/package.json ./common/compiled/node/
COPY common/vanilla/iso/package.json ./common/vanilla/iso/
COPY common/schemas/ ./common/schemas/

# Install dependencies using npm install instead of npm ci
# (npm ci requires exact package-lock.json match which can fail with workspaces)
RUN npm install --omit=dev

# ─── Stage 2: build ───────────────────────────────────────────────────────────
FROM node:${NODE_VERSION}-alpine AS build
ARG APP_NAME

WORKDIR /app

# Copy production deps from deps stage
COPY --from=deps /app/node_modules ./node_modules/

COPY package.json ./
COPY apps/${APP_NAME}/package.json ./apps/${APP_NAME}/
COPY common/compiled/node/package.json ./common/compiled/node/
COPY common/vanilla/iso/package.json ./common/vanilla/iso/
COPY common/schemas/ ./common/schemas/

# Install dev dependencies for knex
RUN npm install

# Copy source code
COPY common/compiled/node/ ./common/compiled/node/
COPY common/vanilla/iso/ ./common/vanilla/iso/
COPY common/schemas/ ./common/schemas/
COPY apps/${APP_NAME}/ ./apps/${APP_NAME}/
COPY scripts/ ./scripts/

# ─── Stage 3: production image ────────────────────────────────────────────────
FROM node:${NODE_VERSION}-alpine AS production
ARG APP_NAME
ARG API_PORT

RUN apk update && apk upgrade --no-cache && \
    apk add --no-cache bash curl postgresql-client redis && \
    addgroup -S appgroup && \
    adduser -S appuser -G appgroup

WORKDIR /app

# Copy production node_modules (hoisted by npm workspaces) and source
COPY --from=deps  /app/node_modules                    ./node_modules/
COPY --from=build /app/common/compiled/node            ./common/compiled/node/
COPY --from=build /app/common/vanilla/iso              ./common/vanilla/iso/
COPY --from=build /app/common/schemas                  ./common/schemas/
COPY --from=build /app/apps/${APP_NAME}                ./apps/${APP_NAME}/
COPY --from=build /app/scripts                         ./scripts/

# Copy entrypoint script
COPY scripts/dbdeploy/entrypoint.sh /app/entrypoint.sh
RUN chmod +x /app/entrypoint.sh

# Set environment
ENV SERVICE_NAME=${APP_NAME}
ENV API_PORT=${API_PORT}
ENV NODE_ENV=production

# Set final WORKDIR before dropping to non-root user
WORKDIR /app/apps/${APP_NAME}

# Drop to non-root user
USER appuser

EXPOSE ${API_PORT}

# Healthcheck
HEALTHCHECK --interval=30s --timeout=5s --start-period=10s --retries=3 \
  CMD wget -qO- http://localhost:${API_PORT}/api/healthcheck || exit 1

# Use entrypoint for database initialization, then run app
ENTRYPOINT ["/app/entrypoint.sh"]
CMD ["node", "src/index.js"]

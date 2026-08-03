# Frontend Dockerfile - Vue.js + Vite (nginx serving static files)
# Repo structure (vue-antd-template monorepo):
#   package.json (root deps) + apps/package.json (apps deps) + apps/web-sample/ (app source)
#   NOTE: apps/web-sample has NO package.json — build is driven from /app/apps via vite config
ARG NODE_VERSION=20

FROM node:${NODE_VERSION}-alpine AS builder
ARG APP_NAME=web-sample
WORKDIR /app

# Copy workspace manifests first for layer caching
COPY package.json ./
COPY apps/package.json ./apps/

# Copy the application source (vite.config.js, envs/, index.html, src)
# NOTE: web-sample imports ../common/msw.js|pwa.js|sentry.js -> copy whole apps/
COPY apps/ ./apps/

# Install root dependencies (vue, antdv, pinia, vite, @vitejs/plugin-vue, dotenv, msw, ...)
# NOTE: package-lock.json is gitignored by template -> use npm install, not npm ci
RUN npm install --no-audit --no-fund

# Install apps-level dependencies (chart.js, leaflet, redoc, rxjs, @sentry/vue)
WORKDIR /app/apps
RUN npm install --no-audit --no-fund

# Build the application (vite root: 'web-sample' relative to /app/apps)
WORKDIR /app/apps
RUN ../node_modules/.bin/vite build --config ${APP_NAME}/vite.config.js --mode development

# Production image
FROM nginx:1.27-alpine AS production
ARG APP_NAME=web-sample

# Copy custom nginx config
COPY nginx.conf /etc/nginx/conf.d/default.conf

# Copy built files
COPY --from=builder /app/apps/${APP_NAME}/dist/ /usr/share/nginx/html/

# Allow non-root nginx to write cache/log/pid paths
RUN mkdir -p /var/cache/nginx/client_temp /var/cache/nginx/proxy_temp /var/cache/nginx/fastcgi_temp /var/cache/nginx/uwsgi_temp /var/cache/nginx/scgi_temp && \
    touch /var/run/nginx.pid && \
    chown -R nginx:nginx /var/cache/nginx /var/log/nginx /var/run/nginx.pid

# Health check
HEALTHCHECK --interval=30s --timeout=5s --start-period=10s --retries=3 \
    CMD wget -qO- http://localhost/ || exit 1

# Switch to non-root user
USER nginx

EXPOSE 80
CMD ["nginx", "-g", "daemon off;"]

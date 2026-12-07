# ===== Fase 1: de React-productiebuild maken met Node =====
# Bouwcontext = de hoofdmap van de repository.
FROM node:22-alpine AS build
WORKDIR /app

# Eerst alleen package.json en package-lock.json: npm ci installeert precies die versies.
COPY frontend/package*.json ./
RUN npm ci

COPY frontend/ ./
RUN npm run build          # maakt de map dist met HTML, CSS en JavaScript

# ===== Fase 2: Nginx levert de gebouwde bestanden =====
FROM nginxinc/nginx-unprivileged:stable-alpine

# Nginx-configuratie als template: ${API_ORIGIN} wordt bij het starten ingevuld.
COPY frontend/nginx/default.conf.template /etc/nginx/templates/default.conf.template
COPY --from=build /app/dist /usr/share/nginx/html

# Lokaal (Compose) heet de API-container "api". In Azure overschrijven we dit.
ENV API_ORIGIN=http://api:8080
EXPOSE 8080

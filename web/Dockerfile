# Se construye desde web/: docker build -t reto-web .

# ---------- Etapa 1: compilar con Node ----------
FROM node:22.12.0-alpine AS build
WORKDIR /app
COPY package.json package-lock.json ./
RUN npm ci
COPY . .
RUN npm run build

# ---------- Etapa 2: servir los archivos estáticos con nginx (usuario sin privilegios) ----------
FROM nginxinc/nginx-unprivileged:1.27.3-alpine AS final
COPY nginx.conf /etc/nginx/conf.d/default.conf
COPY --from=build /app/dist /usr/share/nginx/html
EXPOSE 8080

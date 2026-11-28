# Etapa 1: Compilación de Vue
FROM node:20-alpine AS build
WORKDIR /app
COPY package*.json ./
RUN npm ci
COPY . .

# Variable de entorno en tiempo de compilación para apuntar a la API
ARG VITE_API_URL=http://localhost:5055
ENV VITE_API_URL=$VITE_API_URL

RUN npm run build

# Etapa 2: Servidor web ligero
FROM nginx:alpine
COPY --from=build /app/dist /usr/share/nginx/html
EXPOSE 80
CMD ["nginx", "-g", "daemon off;"]

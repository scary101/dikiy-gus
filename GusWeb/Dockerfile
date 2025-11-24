# Stage 1: Build Blazor WASM
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

COPY . ./
RUN dotnet restore GusWeb.csproj
RUN dotnet publish GusWeb.csproj -c Release -o /app/out

# Stage 2: Nginx
FROM nginx:alpine
COPY --from=build /app/out/wwwroot /usr/share/nginx/html
COPY nginx.conf /etc/nginx/conf.d/default.conf
EXPOSE 80

# nginx запускается по умолчанию CMD ["nginx", "-g", "daemon off;"]

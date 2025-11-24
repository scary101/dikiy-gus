# Stage 1: Build
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /app

# Устанавливаем wget и gnupg для добавления репозитория PostgreSQL
RUN apt-get update && apt-get install -y wget gnupg lsb-release

# Добавляем официальный репозиторий PostgreSQL 17
RUN sh -c 'echo "deb http://apt.postgresql.org/pub/repos/apt $(lsb_release -cs)-pgdg main" > /etc/apt/sources.list.d/pgdg.list' \
    && wget -qO - https://www.postgresql.org/media/keys/ACCC4CF8.asc | apt-key add - \
    && apt-get update \
    && apt-get install -y postgresql-client-17

# Проверяем версию pg_dump (для отладки)
RUN pg_dump --version

# Копируем проект и восстанавливаем зависимости
COPY gus_API.csproj ./
RUN dotnet restore gus_API.csproj

# Копируем весь проект и публикуем
COPY . ./
RUN dotnet publish gus_API.csproj -c Release -o out

# Stage 2: Runtime
FROM mcr.microsoft.com/dotnet/aspnet:9.0
WORKDIR /app
COPY --from=build /app/out ./

EXPOSE 7027
ENTRYPOINT ["dotnet", "gus_API.dll"]

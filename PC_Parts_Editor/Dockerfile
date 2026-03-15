FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /app

# Копируем только файл проекта и восстанавливаем зависимости
COPY *.csproj ./
RUN dotnet restore

# Копируем всё остальное
COPY . .

# Собираем консольную версию
RUN dotnet publish -c Release -o out -p:DOCKER_BUILD=true

# Финальный образ
# ЭТАП 2: Запуск
FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY --from=build /app/out .
ENTRYPOINT ["dotnet", "PC_Parts_Editor.dll"]
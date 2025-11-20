# syntax=docker/dockerfile:1

# ── Build/Publish stage ──────────────────────────────────────────────
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
ARG BUILD_CONFIGURATION=Release

WORKDIR /src

# 依存関係キャッシュ用に csproj を個別コピー
COPY GitHubEnhanceWeb/src/GitHubEnhanceWeb/GitHubEnhanceWeb.csproj GitHubEnhanceWeb/src/GitHubEnhanceWeb/

# restore（ソリューションでもOKですが csproj で十分）
RUN dotnet restore GitHubEnhanceWeb/src/GitHubEnhanceWeb/GitHubEnhanceWeb.csproj

# 残りのソースをまとめてコピー
COPY . .

# publish（自己完結でOKなように UseAppHost=false）
WORKDIR /src/GitHubEnhanceWeb/src/GitHubEnhanceWeb
RUN dotnet publish ./GitHubEnhanceWeb.csproj -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

# ── Runtime stage ────────────────────────────────────────────────────
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app

# ACA は 8080 を使うのが素直
ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080

# build ステージから成果物をコピー
COPY --from=build /app/publish .

ENTRYPOINT ["dotnet", "GitHubEnhanceWeb.dll"]

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /app

# Copy solution and project files
COPY *.sln .
COPY BlockchainWebApi/*.csproj ./BlockchainWebApi/

# Restore dependencies
RUN dotnet restore BlockchainWebApi/BlockchainWebApi.csproj

# Copy everything else
COPY . .

# Build and publish a release
WORKDIR /app/BlockchainWebApi
RUN dotnet publish -c Release -o /out
#RUN dotnet publish BlockchainWebApi.csproj -c Release -o /out

# Build runtime image
FROM mcr.microsoft.com/dotnet/aspnet:8.0
WORKDIR /app
COPY --from=build /out .
ENTRYPOINT ["dotnet", "BlockchainWebApi.dll"]
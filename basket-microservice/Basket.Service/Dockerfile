# mcr = microsoft container registry. This line just imports the dotnet runtime that is used to run build applications
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
# sets the current working directory inside the container (docker container has it's own filesystem)
WORKDIR /app

# This line imports the dotnet SDK, used for application development
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
# Defines a build time variable named 'BUILD_CONFIGURATION'
ARG BUILD_CONFIGURATION=Release

# Copy the file from host machine to docker image. Source --> Left, Destination --> Right. 
COPY ["basket-microservice/Basket.Service/Basket.Service.csproj", "Basket.Service/"]
# Copy the local nuget packages to container
COPY ["local-nuget-packages/", "/local-nuget-packages/"]
# Copy nuget.config to container
COPY ["basket-microservice/nuget.config", "./"]
# Run the dotnet restore command on the copied project file in docker container.
RUN dotnet restore "Basket.Service/Basket.Service.csproj"

# Copy the artifacts from Basket.Service directory in my computer to /app/Basket.Service directory in docker container
COPY ["basket-microservice/Basket.Service/", "Basket.Service/"]
# Change working directory to /app/Basket.Service
WORKDIR "Basket.Service"
# Execute dotnet build command in the /app/Basket.Service directory with 'Release' configuration and store build results in /app/build
RUN dotnet build "Basket.Service.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
# publish the artifacts in directory /app/publish.
RUN dotnet publish "Basket.Service.csproj" -c $BUILD_CONFIGURATION -o /app/publish

# Use the dotnet runtime (not SDK) for final docker image to be small and production ready.
FROM base AS final
WORKDIR /app
# Copy from the earlier publish stage (--from=publish) from source '/app/publish' to current destination in docker container (.)
COPY --from=publish /app/publish .
# Command that runs when the container starts
# command is 'dotnet'
# item to run is Basket.Service.dll
ENTRYPOINT ["dotnet", "Basket.Service.dll"]
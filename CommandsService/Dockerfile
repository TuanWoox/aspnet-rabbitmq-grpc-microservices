# =============================================
# STAGE 1 - BUILD
# Use the full .NET SDK image to build the app
# AS build-env gives this stage a name so we can reference it later
# =============================================
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build-env

# Set the working directory inside the container
# All following commands run from this folder
WORKDIR /app 

# Copy only the .csproj file first (for layer caching)
# If .csproj hasn't changed, Docker skips restore on next build (faster)
COPY *.csproj ./

# Download all NuGet dependencies defined in .csproj
RUN dotnet restore

# Copy everything else (your actual source code)
COPY . ./

# Build and publish the app in Release mode
# -c Release = optimized build (no debug symbols)
# -o out     = output the result into a folder called "out"
RUN dotnet publish -c Release -o out 

# =============================================
# STAGE 2 - RUNTIME
# Use the smaller ASP.NET runtime image (no build tools)
# This keeps the final image lean
# =============================================
FROM mcr.microsoft.com/dotnet/aspnet:9.0 

# Set working directory for the runtime container
WORKDIR /app

# Copy only the published output from Stage 1 (build-env)
# We don't copy source code or build tools — just the compiled app
COPY --from=build-env /app/out . 

# ENTRYPOINT = the fixed command that always runs when container starts
# This container's sole job is to run CommandsService.dll — it never changes
ENTRYPOINT [ "dotnet", "CommandsService.dll" ]
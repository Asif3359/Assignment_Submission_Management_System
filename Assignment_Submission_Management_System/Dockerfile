# # Development requierd
# FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
# USER $APP_UID
# WORKDIR /app
# EXPOSE 8080
# EXPOSE 8081

# FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
# ARG BUILD_CONFIGURATION=Release
# WORKDIR /src
# COPY ["Assignment_Submission_Management_System/Assignment_Submission_Management_System.csproj", "Assignment_Submission_Management_System/"]
# RUN dotnet restore "Assignment_Submission_Management_System/Assignment_Submission_Management_System.csproj"
# COPY . .
# WORKDIR "/src/Assignment_Submission_Management_System"
# RUN dotnet build "./Assignment_Submission_Management_System.csproj" -c $BUILD_CONFIGURATION -o /app/build

# FROM build AS publish
# ARG BUILD_CONFIGURATION=Release
# RUN dotnet publish "./Assignment_Submission_Management_System.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

# FROM base AS final
# WORKDIR /app
# COPY --from=publish /app/publish .
# ENTRYPOINT ["dotnet", "Assignment_Submission_Management_System.dll"]


# Production requierd
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
USER $APP_UID
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src

# Copy the .csproj file (now it's directly in the context)
COPY ["Assignment_Submission_Management_System.csproj", "."]
RUN dotnet restore "Assignment_Submission_Management_System.csproj"

# Copy everything else
COPY . .
RUN dotnet build "Assignment_Submission_Management_System.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
RUN dotnet publish "Assignment_Submission_Management_System.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "Assignment_Submission_Management_System.dll"]
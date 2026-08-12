FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY ["OtechFlow/OtechFlow.csproj", "OtechFlow/"]
RUN dotnet restore "OtechFlow/OtechFlow.csproj"
COPY . .
WORKDIR "/src/OtechFlow"
RUN dotnet publish -c Release -o /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app
COPY --from=build /app/publish .
RUN mkdir -p /app/data
ENV ASPNETCORE_URLS=http://+:10000
EXPOSE 10000
ENTRYPOINT ["dotnet", "OtechFlow.dll"]

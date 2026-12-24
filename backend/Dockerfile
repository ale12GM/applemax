FROM mcr.microsoft.com/dotnet/sdk:10.0 AS compilacion
WORKDIR /src

COPY ManzanaShop.slnx ./
COPY src/ManzanaShop.Api/ManzanaShop.Api.csproj src/ManzanaShop.Api/
RUN dotnet restore src/ManzanaShop.Api/ManzanaShop.Api.csproj

COPY src/ src/
RUN dotnet publish src/ManzanaShop.Api/ManzanaShop.Api.csproj \
    -c Release \
    -o /app/publicacion \
    --no-restore \
    -p:OpenApiGenerateDocuments=false

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS ejecucion
WORKDIR /app
COPY --from=compilacion /app/publicacion ./

ENV ASPNETCORE_ENVIRONMENT=Production
ENV ASPNETCORE_HTTP_PORTS=8080
EXPOSE 8080

ENTRYPOINT ["dotnet", "ManzanaShop.Api.dll"]

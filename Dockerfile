FROM mcr.microsoft.com/dotnet/sdk:10.0 AS sdk
WORKDIR /src
COPY global.json .
COPY backend/FoodDelivery.Service/FoodDelivery.Service.csproj backend/FoodDelivery.Service/
COPY backend/FoodDelivery.Database/FoodDelivery.Database.csproj backend/FoodDelivery.Database/

FROM sdk AS tests
COPY backend/FoodDelivery.UnitTests/FoodDelivery.UnitTests.csproj backend/FoodDelivery.UnitTests/
RUN dotnet restore backend/FoodDelivery.UnitTests
COPY backend/FoodDelivery.Service backend/FoodDelivery.Service
COPY backend/FoodDelivery.Database backend/FoodDelivery.Database
COPY backend/FoodDelivery.UnitTests backend/FoodDelivery.UnitTests
CMD ["dotnet", "test", "backend/FoodDelivery.UnitTests", "-c", "Release", "--no-restore"]

FROM sdk AS build
COPY backend/FoodDelivery.Api/FoodDelivery.Api.csproj backend/FoodDelivery.Api/
RUN dotnet restore backend/FoodDelivery.Api
COPY backend/FoodDelivery.Service backend/FoodDelivery.Service
COPY backend/FoodDelivery.Database backend/FoodDelivery.Database
COPY backend/FoodDelivery.Api backend/FoodDelivery.Api
RUN dotnet publish backend/FoodDelivery.Api -c Release --no-restore -o /publish

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS api
WORKDIR /app
COPY --from=build /publish .
USER $APP_UID
EXPOSE 8080
ENTRYPOINT ["dotnet", "FoodDelivery.Api.dll"]

dotnet run --project src/BuildingBlocks/Web/Web.csproj

winget install k6 --source winget
winget install --id GrafanaLabs.k6 --exact --source winget
k6 version
k6 run tests/k6/product-favorites.js
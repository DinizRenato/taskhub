FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build

WORKDIR /src
COPY ["src/MyCompany.Taskhub.Web.Host/MyCompany.Taskhub.Web.Host.csproj", "src/MyCompany.Taskhub.Web.Host/"]
COPY ["src/MyCompany.Taskhub.Web.Core/MyCompany.Taskhub.Web.Core.csproj", "src/MyCompany.Taskhub.Web.Core/"]
COPY ["src/MyCompany.Taskhub.Application/MyCompany.Taskhub.Application.csproj", "src/MyCompany.Taskhub.Application/"]
COPY ["src/MyCompany.Taskhub.Core/MyCompany.Taskhub.Core.csproj", "src/MyCompany.Taskhub.Core/"]
COPY ["src/MyCompany.Taskhub.EntityFrameworkCore/MyCompany.Taskhub.EntityFrameworkCore.csproj", "src/MyCompany.Taskhub.EntityFrameworkCore/"]
WORKDIR "/src/src/MyCompany.Taskhub.Web.Host"
RUN dotnet restore 

WORKDIR /src
COPY ["src/MyCompany.Taskhub.Web.Host", "src/MyCompany.Taskhub.Web.Host"]
COPY ["src/MyCompany.Taskhub.Web.Core", "src/MyCompany.Taskhub.Web.Core"]
COPY ["src/MyCompany.Taskhub.Application", "src/MyCompany.Taskhub.Application"]
COPY ["src/MyCompany.Taskhub.Core", "src/MyCompany.Taskhub.Core"]
COPY ["src/MyCompany.Taskhub.EntityFrameworkCore", "src/MyCompany.Taskhub.EntityFrameworkCore"]
WORKDIR "/src/src/MyCompany.Taskhub.Web.Host"
RUN dotnet publish -c Release -o /publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:8.0
EXPOSE 80
WORKDIR /app
COPY --from=build /publish .
ENTRYPOINT ["dotnet", "MyCompany.Taskhub.Web.Host.dll"]

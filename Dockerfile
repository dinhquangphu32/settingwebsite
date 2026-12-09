# Giai đoạn 1: Build dự án (Nếu XS.csproj ghi net8.0 hoặc net9.0 thì đổi 10.0 thành 8.0 hoặc 9.0)
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY ["XS/XS.csproj", "XS/"]
RUN dotnet restore "XS/XS.csproj"
COPY . .
WORKDIR "/src/XS"
RUN dotnet publish "XS.csproj" -c Release -o /app/publish

# Giai đoạn 2: Chạy ứng dụng
FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY --from=build /app/publish .
ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080
ENTRYPOINT ["dotnet", "XS.dll"]

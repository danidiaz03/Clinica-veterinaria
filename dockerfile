# Etapa 1: Compilación (Build)
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build

# Establece /app como el directorio raíz para nuestro código en el contenedor
WORKDIR /app

# Copia todo el contenido de tu repositorio al directorio /app dentro del contenedor.
COPY . .

# Restaura las dependencias de la solución.
# Con el .sln corregido, esto encontrará /app/ClinicaVeterinaria/ClinicaVeterinaria.csproj
RUN dotnet restore ClinicaVeterinaria.sln

# Establece el directorio de trabajo a la carpeta específica del proyecto para la publicación.
WORKDIR "/app/ClinicaVeterinaria"

# Publica la aplicación.
RUN dotnet publish "ClinicaVeterinaria.csproj" -c Release -o /app/publish


# Etapa 2: Ejecución (Runtime)
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime

# Establece /app como el directorio de trabajo para la etapa de runtime
WORKDIR /app

# Copia la aplicación publicada desde la etapa de 'build'
COPY --from=build /app/publish .

# Configura el puerto
ENV ASPNETCORE_URLS=http://+:10000
EXPOSE 10000

# Define el comando para ejecutar la aplicación
ENTRYPOINT ["dotnet", "ClinicaVeterinaria.dll"]
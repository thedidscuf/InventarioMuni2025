@echo off
echo ========================================
echo Construyendo Sistema de Inventario Municipal
echo ========================================

echo.
echo 1. Restaurando paquetes NuGet...
dotnet restore
if errorlevel 1 (
    echo Error al restaurar paquetes NuGet
    pause
    exit /b 1
)

echo.
echo 2. Compilando el proyecto...
dotnet build --configuration Release
if errorlevel 1 (
    echo Error al compilar el proyecto
    pause
    exit /b 1
)

echo.
echo 3. Publicando aplicacion...
dotnet publish --configuration Release --output ./publish --self-contained false
if errorlevel 1 (
    echo Error al publicar la aplicacion
    pause
    exit /b 1
)

echo.
echo ========================================
echo Construccion completada exitosamente!
echo ========================================
echo.
echo La aplicacion se encuentra en: ./publish/InventarioMunicipal.exe
echo.
pause
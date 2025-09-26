#!/bin/bash

echo "========================================"
echo "Construyendo Sistema de Inventario Municipal"
echo "========================================"

echo ""
echo "1. Restaurando paquetes NuGet..."
dotnet restore
if [ $? -ne 0 ]; then
    echo "Error al restaurar paquetes NuGet"
    exit 1
fi

echo ""
echo "2. Compilando el proyecto..."
dotnet build --configuration Release
if [ $? -ne 0 ]; then
    echo "Error al compilar el proyecto"
    exit 1
fi

echo ""
echo "3. Publicando aplicacion..."
dotnet publish --configuration Release --output ./publish --self-contained false
if [ $? -ne 0 ]; then
    echo "Error al publicar la aplicacion"
    exit 1
fi

echo ""
echo "========================================"
echo "Construccion completada exitosamente!"
echo "========================================"
echo ""
echo "La aplicacion se encuentra en: ./publish/InventarioMunicipal.exe"
echo ""
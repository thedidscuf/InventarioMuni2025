# Sistema de Inventario Municipal

## Descripción

Aplicación de escritorio en C# Windows Forms para la gestión de inventario de bodegas municipales. Desarrollada con estilo clásico similar a Windows XP/Visual Basic, conectada a base de datos SQLite.

## Características Principales

### Gestión de Productos
- CRUD completo de productos
- Campos: ID, Código interno, Nombre, Categoría, Cantidad, Unidad de medida, Precio, Fecha de ingreso, Observaciones
- Búsqueda avanzada por nombre, código o categoría
- Validación de campos obligatorios

### Gestión de Departamentos
- CRUD completo de departamentos municipales
- Campos: ID, Nombre, Encargado, Observaciones
- Asignación de productos a departamentos
- Control de inventario por departamento

### Control de Movimientos
- Registro automático de entradas y salidas
- Asignación de productos a departamentos
- Devolución de productos a bodega general
- Historial completo de movimientos con fechas

### Reportes en Excel
- **Inventario General**: Listado completo con valor total
- **Inventario por Departamentos**: Productos asignados a cada departamento
- **Movimientos**: Registro de todas las operaciones del período
- Exportación automática con formato profesional

## Requisitos Técnicos

### Requisitos del Sistema
- Windows 7 o superior
- .NET Framework 4.7.2 o superior
- 100 MB de espacio en disco
- 512 MB de RAM mínimo

### Dependencias
- Microsoft.Data.Sqlite (7.0.0)
- EPPlus (6.2.10) - Para exportación a Excel
- System.Drawing.Common (7.0.0)

## Instalación

### Método 1: Compilación desde Visual Studio

1. **Requisitos previos:**
   - Visual Studio 2019 o superior
   - .NET 6.0 SDK
   - SQLite tools

2. **Pasos de instalación:**
   ```bash
   # Clonar o descargar el proyecto
   cd InventarioMunicipal
   
   # Restaurar paquetes NuGet
   dotnet restore
   
   # Compilar el proyecto
   dotnet build
   
   # Ejecutar
   dotnet run
   ```

### Método 2: Ejecución directa

1. Descargar la versión compilada
2. Ejecutar `InventarioMunicipal.exe`
3. La base de datos se creará automáticamente

## Estructura del Proyecto

```
InventarioMunicipal/
├── Data/                    # Capa de acceso a datos
│   ├── DatabaseConnection.cs
│   ├── ProductoRepository.cs
│   ├── DepartamentoRepository.cs
│   ├── InventarioDepartamentoRepository.cs
│   └── MovimientoRepository.cs
├── Models/                  # Modelos de datos
│   ├── Producto.cs
│   ├── Departamento.cs
│   ├── InventarioDepartamento.cs
│   └── Movimiento.cs
├── Forms/                   # Formularios Windows
│   ├── MainForm.cs         # Formulario principal
│   ├── ProductosForm.cs    # Gestión de productos
│   ├── DepartamentosForm.cs # Gestión de departamentos
│   ├── MovimientosForm.cs  # Control de movimientos
│   ├── ReportesForm.cs     # Generación de reportes
│   └── [Otros formularios]
├── Program.cs              # Punto de entrada
├── InventarioMunicipal.csproj
└── app.config
```

## Uso del Sistema

### Primer Inicio
1. Ejecutar la aplicación
2. La base de datos se creará automáticamente
3. Comenzar agregando productos y departamentos

### Flujo Típico de Operación

1. **Agregar Productos:**
   - Ir a Archivo → Inventario General
   - Click en "Agregar"
   - Completar todos los campos obligatorios
   - Guardar

2. **Crear Departamentos:**
   - Ir a Archivo → Departamentos
   - Click en "Agregar"
   - Ingresar nombre y encargado
   - Guardar

3. **Asignar Productos:**
   - En Departamentos, seleccionar uno y click "Ver Inventario"
   - Click en "Asignar Producto"
   - Seleccionar producto y cantidad
   - Confirmar la asignación

4. **Generar Reportes:**
   - Ir a Archivo → Reportes
   - Seleccionar tipo de reporte
   - Elegir rango de fechas
   - Exportar a Excel

## Seguridad y Respaldos

### Base de Datos
- La base de datos SQLite se almacena en: `%APPDATA%\InventarioMunicipal\InventarioMunicipal.db`
- Para respaldar: copiar el archivo `.db` a una ubicación segura
- Para restaurar: reemplazar el archivo `.db` existente

### Consideraciones de Seguridad
- La aplicación no incluye sistema de login (versión básica)
- Se recomienda respaldo regular de la base de datos
- Los archivos Excel exportados contienen información sensible

## Solución de Problemas

### Error de conexión a base de datos
- Verificar permisos de escritura en la carpeta de datos
- Ejecutar la aplicación como administrador si es necesario

### Error al exportar a Excel
- Verificar que Excel no esté ejecutándose
- Asegurar permisos de escritura en la carpeta de destino

### Error de dependencias
- Ejecutar `dotnet restore` para restaurar paquetes NuGet
- Verificar que todas las dependencias estén instaladas

## Características Adicionales

### Funcionalidades Implementadas
- ✅ CRUD completo de productos y departamentos
- ✅ Búsqueda avanzada con filtros
- ✅ Asignación y devolución de productos
- ✅ Control de inventario por departamento
- ✅ Registro automático de movimientos
- ✅ Exportación a Excel con formato
- ✅ Validación de campos obligatorios
- ✅ Manejo de errores y excepciones
- ✅ Interfaz estilo clásico (Windows XP/VB)
- ✅ Base de datos SQLite integrada

### Funcionalidades Futuras (Roadmap)
- Sistema de login con roles (Administrador/Usuario)
- Copia de seguridad automática de base de datos
- Búsqueda avanzada con múltiples filtros
- Dashboard con gráficos estadísticos
- Alertas de stock mínimo
- Código de barras para productos

## Soporte y Mantenimiento

### Documentación Adicional
- Código comentado y estructurado
- Validaciones en todos los formularios
- Manejo de errores con mensajes descriptivos

### Actualizaciones
- El sistema utiliza .NET 6.0 para compatibilidad a largo plazo
- SQLite como base de datos ligera y portable
- Arquitectura en capas para fácil mantenimiento

## Licencia

Este sistema fue desarrollado específicamente para uso municipal. 
Se permite la modificación y distribución interna.

## Autor

Sistema de Inventario Municipal v1.0
Desarrollado para la gestión eficiente de bodegas municipales.
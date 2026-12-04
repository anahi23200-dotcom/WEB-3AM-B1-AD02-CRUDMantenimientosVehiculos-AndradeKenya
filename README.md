# AD02 — CRUD de Mantenimientos de Vehículos

Sistema web desarrollado en **C# / ASP.NET Core MVC** con **arquitectura de tres capas** y acceso a datos mediante **ADO.NET (`Microsoft.Data.SqlClient`)** conectado a **SQL Server** (`MantenimientosVehiculosDB`).

## Arquitectura en 3 Capas
* **Capa de Presentación (`Controllers/`, `Views/`, `wwwroot/`):** Controladores MVC (`MantenimientosController`), vistas Razor (`Index`, `Crear`, `Editar`) y estilos visuales limpios.
* **Capa de Negocio (`Services/`):** Interfaces y servicios (`IMantenimientoService`, `MantenimientoService`) encargados de las validaciones, reglas de negocio y control de operaciones.
* **Capa de Datos (`Repositories/`, `Models/`):** Repositorios (`ICatalogoRepository`, `CatalogoRepository`, `IMantenimientoRepository`, `MantenimientoRepository`) con consultas SQL parametrizadas mediante `Microsoft.Data.SqlClient` y modelos (`Vehiculo`, `TipoMantenimiento`, `Mantenimiento`, `ResultadoOperacion`).

## Requisitos y Ejecución
1. Abrir **SQL Server Management Studio (SSMS)** y ejecutar el script `AD02_MantenimientosVehiculos/Script_AD02_MantenimientosVehiculos.sql` para crear y poblar la base de datos **`MantenimientosVehiculosDB`**.
2. Abrir la solución en **Visual Studio** y verificar en `appsettings.json` que la cadena de conexión apunte a `.` y `MantenimientosVehiculosDB`.
3. Ejecutar el proyecto con **Ctrl + F5** y navegar a `/Mantenimientos`.

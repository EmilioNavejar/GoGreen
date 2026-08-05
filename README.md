# Go Green Grill & Bar - POS & KDS System

![C#](https://img.shields.io/badge/C%23-239120?style=for-the-badge&logo=csharp&logoColor=white)
![.NET 8](https://img.shields.io/badge/.NET_8-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)
![SQL Server](https://img.shields.io/badge/SQL_Server-CC2927?style=for-the-badge&logo=microsoftsqlserver&logoColor=white)
![Angular 17](https://img.shields.io/badge/Angular_17-DD0031?style=for-the-badge&logo=angular&logoColor=white)
![TypeScript](https://img.shields.io/badge/TypeScript-007ACC?style=for-the-badge&logo=typescript&logoColor=white)
![Tailwind CSS](https://img.shields.io/badge/Tailwind_CSS-38B2AC?style=for-the-badge&logo=tailwindcss&logoColor=white)

## Descripción

Go Green Grill & Bar es una plataforma integral de gestión restaurantera (**POS y KDS**) diseñada bajo un paradigma de ingeniería de software de alta disponibilidad.

Su arquitectura permite la sincronización inmediata entre el punto de toma de pedidos y las estaciones de preparación (**Cocina y Barra**), eliminando la latencia y los errores de comunicación.

Desarrollada utilizando los principios de **Clean Architecture**, la solución cuenta con:

- Un backend robusto en **.NET 8**
- Almacenamiento seguro en **SQL Server** normalizado hasta **3FN**
- Un frontend dinámico y reactivo en **Angular 17+**
- Comunicación en tiempo real mediante **SignalR**

## Características Principales

- **Gestión de Salón y POS**  
  Control visual del mapa de mesas, apertura y cierre de cuentas, división de pagos por comensal y motor de modificadores para personalización avanzada de platillos.

- **Sistema KDS (Kitchen Display System)**  
  Visualización interactiva de pedidos en tiempo real en cocina y barra, con alertas de prioridad y cronómetros de preparación mediante SignalR.

- **Inventario y Stock Dinámico**  
  Cálculo matemático de existencias; las recetas descuentan automáticamente los insumos exactos del almacén tras cada venta. Incluye semáforo de alertas de stock mínimo.

- **Dashboard Administrativo**  
  Monitoreo en tiempo real de métricas financieras (KPIs) como ventas totales, ticket promedio, top 5 de productos más vendidos y bitácora de operaciones.

- **Gestión de Caja y Propinas**  
  Apertura de turno, cálculo y retención de aportación de casa sobre propinas, y emisión de Corte Z con auditoría de diferencias (sobrante/faltante).

- **Seguridad Basada en Roles (RBAC)**  
  Acceso rápido mediante teclado numérico con PIN cifrado en SHA-256. Roles definidos para Mesero, Cajero, Cocina/Barra y Administrador.

## Capturas de Pantalla

- ![Mapa de Mesas / POS](assets/screenshots/mesas.png)
- ![Sistema KDS](assets/screenshots/kitchen.png)
- ![Dashboard Administrativo](assets/screenshots/dashboard.png)
- ![Inicio de Sesión](assets/screenshots/login.png)

## Stack Tecnológico

### Backend y Base de Datos

- **C# / .NET 8.0** (Web API)
- **Arquitectura:** Clean Architecture
- **ORM:** Entity Framework Core (Code-First)
- **Base de Datos:** Microsoft SQL Server 2022
- **Tiempo Real:** SignalR
- **Autenticación:** ASP.NET Core Identity (JWT / PIN Hashing)

### Frontend

- **Angular 17+** (SPA)
- **Lenguaje:** TypeScript
- **Estilos:** Tailwind CSS / SCSS

## Instalación y Configuración

Sigue estos pasos para ejecutar el proyecto en tu entorno local.

### Requisitos previos

- [.NET SDK 8.0](https://dotnet.microsoft.com/download)
- **Node.js (LTS)** y **Angular CLI**
    npm install -g @angular/cli
    Instancia de SQL Server
    SQL Server Management Studio (SSMS)

### Pasos para ejecutar

Pasos para ejecutar
1. Clonar el repositorio
bash git clone https://github.com/EmilioNavejar/GoGreen cd GoGreen

2. Configurar y levantar el Backend (.NET API)
Abre una terminal y navega hacia la carpeta del backend: bash cd GoGreen/Backend

Abre el archivo appsettings.json y ajusta la Connection String para tu servidor SQL Server.

Ejecuta las migraciones para crear la base de datos: bash dotnet ef database update dotnet run

Nota: Deja esta terminal abierta. La API normalmente estará disponible en https://localhost:5093 o en el puerto configurado.

3. Levantar el Frontend (Angular)
Abre una nueva terminal y navega hacia la carpeta del frontend: bash cd GoGreen/Frontend npm install

Verifica que la URL del backend en src/environments/environment.ts sea correcta.

Luego ejecuta: bash ng serve -o
# Sistema de Reservas de Espacios 

Aplicación web desarrollada en **ASP.NET Core MVC** con **Entity Framework Core** para la gestión de reservas de espacios deportivos (fútbol, baloncesto, piscina).

---

## Requisitos previos

Antes de ejecutar el proyecto, asegúrate de tener instalado lo siguiente:

- [.NET 9 SDK](https://dotnet.microsoft.com/download) o superior
- [MySQL](https://dev.mysql.com/downloads/installer/) 
- Un editor de código como [Visual Studio 2022](https://visualstudio.microsoft.com/) o [Rider](https://www.jetbrains.com/es-es/rider/)

---

## Instalación y configuración

### 1. Clonar el repositorio

```bash
git clone https://github.com/VPalacioSerna/PruebaCSharp.git
cd PruebaCSharp
```

### 2. Configurar la cadena de conexión

Abre el archivo `appsettings.json` y reemplaza la cadena de conexión con los datos de tu servidor SQL Server:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=TU_SERVIDOR;Database=BD_con_datos;Trusted_Connection=True;TrustServerCertificate=True;"
  }
}
```
### 3. Restaurar dependencias

```bash
dotnet restore
```

### 4. Aplicar las migraciones

Esto creará la base de datos y todas las tablas automáticamente:

```bash
dotnet ef database update
```

> Si el comando `dotnet ef` no está disponible, instálalo con:
> ```bash
> dotnet tool install --global dotnet-ef
> ```

### 5. Ejecutar el proyecto

```bash
dotnet run
```
---

## Estructura del proyecto

```
PruebaCSharp/
├── Controllers/        # Controladores MVC (User, Space, Reservation)
├── Models/             # Entidades de la base de datos
├── DTO/                # Objetos de transferencia de datos
├── Interfaces/         # Contratos de los servicios
├── Service/            # Lógica de negocio
├── Data/               # Contexto de Entity Framework
├── Migrations/         # Migraciones de la base de datos
├── Views/              # Vistas Razor
├── Response/           # Envuelve la respuesta de cada servicio (success / error)
└── wwwroot/            # Archivos estáticos (CSS, JS)
```

---

## Funcionalidades principales

- **Usuarios** — Registro, edición y eliminación de usuarios con validación de documento y correo único.
- **Espacios** — Gestión de espacios deportivos con tipo (fútbol, baloncesto, piscina) y capacidad.
- **Reservas** — Creación y seguimiento de reservas con estados: `Activa`, `Cancelada` y `Finalizada`. Las reservas canceladas o finalizadas no pueden modificarse.

---

## Autor

| Campo        | Información               |
|--------------|---------------------------|
| **Nombre**   | Valentina Palacio         |
| **GitHub**   | github.com/VPalacioSerna  |

---

*Proyecto desarrollado como prueba técnica en C# con ASP.NET Core MVC.*
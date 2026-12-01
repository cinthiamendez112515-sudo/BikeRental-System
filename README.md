# 🚲 BikeRental System - Sistema de Gestión de Alquiler de Bicicletas

[![.NET](https://img.shields.io/badge/.NET-8.0-512BD4?style=flat&logo=dotnet)](https://dotnet.microsoft.com/)
[![Blazor](https://img.shields.io/badge/Frontend-Blazor%20WebAssembly-512BD4?style=flat&logo=blazor)](https://dotnet.microsoft.com/apps/aspnet/web-apps/blazor)
[![Entity Framework Core](https://img.shields.io/badge/ORM-EF%20Core%208.0-68217A?style=flat&logo=visualstudio)](https://docs.microsoft.com/ef/core/)
[![SQL Server](https://img.shields.io/badge/Database-SQL%20Server-CC292B?style=flat&logo=microsoftsqlserver)](https://www.microsoft.com/sql-server)

1. Idea del Proyecto y Descripción General

El **Sistema de Gestión de Alquiler de Bicicletas (BikeRental System)** es una solución informática distribuida desarrollada bajo arquitectura limpia en N-Capas y los principios de la **Programación Orientada a Objetos (POO)**. 

El sistema está diseñado para automatizar y optimizar las operaciones diarias de un centro de alquiler de bicicletas, permitiendo:
* Registrar y gestionar el catálogo de bicicletas disponible.
* Administrar los registros de clientes.
* Gestionar el ciclo de vida completo de los alquileres (registro de préstamos, cálculo de fechas y procesamiento de devoluciones en tiempo real).
* Mantener la persistencia centralizada en **SQL Server** mediante **Entity Framework Core**.

---

2. Objetivos y Alcance

### Objetivo General
Desarrollar un sistema de software distribuido modular con backend en **ASP.NET Core Web API**, persistencia en **SQL Server** e interfaz de usuario reactiva en **Blazor WebAssembly**, aplicando separación estricta de capas y patrones avanzadas de POO.

### Alcance
* **Mantenimiento (CRUD):** Gestión de Bicicletas, Clientes y Alquileres.
* **Lógica de Negocio:** Validación de disponibilidad de bicicletas, estado activo/inactivo de clientes, cálculo de duración de alquileres y actualización automática de devoluciones.
* **Consumo Distribuido:** Separación física/lógica entre el Frontend (Blazor WebAssembly) y el Backend (Web API RESTful HTTP/JSON).

---

3. Arquitectura Propuesta (Separación en Capas)

El proyecto implementa una arquitectura distribuida por capas desacopladas, garantizando mantenibilidad, escalabilidad y mantenencia del principio de responsabilidad única (*SRP*):

| Capa | Nombre del Proyecto | Responsabilidad y Componentes |
| :--- | :--- | :--- |
| **Frontend** | `BikeRental.Web` | Interfaz gráfica interactiva desarrollada en **Blazor WebAssembly** con diseño retro Y2K. Consume los servicios REST del backend mediante `HttpClient`. |
| **API Layer** | `BikeRental.Api` | Controladores REST (`BikesController`, `CustomersController`, `RentalsController`). Expone endpoints en formato JSON y maneja códigos HTTP estandarizados. |
| **Application** | `BikeRental.Application` | Lógica de aplicación, DTOs (`BikeDto`, `CustomerDto`, `RentalDto`), validaciones mediante *Data Annotations* y servicios de coordinación de negocio. |
| **Infrastructure** | `BikeRental.Infrastructure` | Implementación de acceso a datos con **Entity Framework Core**, configuración del `DbContext`, migraciones y patrón *Repository* (`Repository<T>`). |
| **Domain** | `BikeRental.Domain` | Núcleo del sistema con las entidades principales (`Bike`, `Customer`, `Rental`), enums de estado y la clase abstracta base `BaseEntity`. |

---

Aplicación de Conceptos de Programación Orientada a Objetos (POO)

El proyecto demuestra un dominio riguroso de los pilares de POO:

 A. Clases Abstractas e Herencia
Se implementa la clase abstracta base `BaseEntity` de la cual heredan todas las entidades del dominio, promoviendo la reutilización de código y la estandarización de atributos de auditoría.

```csharp
namespace BikeRental.Domain.Common;

public abstract class BaseEntity
{
    public int Id { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
    public bool IsActive { get; set; } = true;

    // Método abstracto para validación de consistencia
    public abstract bool IsValid();
}
```

 B. Encapsulamiento y Constructores
Las clases normales (`Bike`, `Customer`, `Rental`) protegen su estado interno mediante propiedades y constructores parametrizados para garantizar estados iniciales válidos.

```csharp
public class Rental : BaseEntity
{
    public int BikeId { get; private set; }
    public int CustomerId { get; private set; }
    public DateTime RentalDate { get; private set; }
    public DateTime? ReturnDate { get; private set; }
    public string Status { get; private me; } // "En curso", "Devuelto"

    // Constructor por defecto requerido por EF Core
    public Rental() { }

    // Constructor parametrizado con inicialización explícita
    public Rental(int bikeId, int customerId)
    {
        BikeId = bikeId;
        CustomerId = customerId;
        RentalDate = DateTime.Now;
        Status = "En curso";
    }

    public void CompleteReturn()
    {
        ReturnDate = DateTime.Now;
        Status = "Devuelto";
        UpdatedAt = DateTime.Now;
    }

    public override bool IsValid() => BikeId > 0 && CustomerId > 0;
}
```

 C. Polimorfismo y Sobrecarga de Métodos
Se aplican sobrecargas de métodos (*Overloading*) en los servicios de la capa de aplicación y repositorio para permitir múltiples formas de consulta e interacción.

```csharp
public interface IBikeService
{
    Task<IEnumerable<BikeDto>> GetAllAsync();
    // Sobrecarga 1: Búsqueda por ID
    Task<BikeDto?> GetByIdAsync(int id);
    // Sobrecarga 2: Búsqueda y filtrado por disponibilidad o modelo
    Task<IEnumerable<BikeDto>> GetBikesAsync(bool onlyAvailable);
    Task<IEnumerable<BikeDto>> GetBikesAsync(string modelFilter);
}
```

---

 5. Diseño Preliminar y Diagrama de Clases

```mermaid
classDiagram
    class BaseEntity {
        <<Abstract>>
        +int Id
        +DateTime CreatedAt
        +DateTime? UpdatedAt
        +bool IsActive
        +IsValid()* bool
    }

    class Bike {
        +string Model
        +string Category
        +bool IsAvailable
        +decimal HourlyRate
        +IsValid() bool
    }

    class Customer {
        +string FirstName
        +string LastName
        +string Email
        +string IdentificationNumber
        +IsValid() bool
    }

    class Rental {
        +int BikeId
        +int CustomerId
        +DateTime RentalDate
        +DateTime? ReturnDate
        +string Status
        +CompleteReturn() void
        +IsValid() bool
    }

    BaseEntity <|-- Bike
    BaseEntity <|-- Customer
    BaseEntity <|-- Rental
    Rental "1" --> "1" Bike : Ref
    Rental "1" --> "1" Customer : Ref
```

---

 6. Matriz de Requerimientos Funcionales y No Funcionales

 Requerimientos Funcionales
| Código | Descripción del Requerimiento | Prioridad | Estado |
| :--- | :--- | :--- | :--- |
| **RF-01** | Registrar clientes con nombre, apellido, email e identificación. | Alta | ✅ Implementado |
| **RF-02** | Consultar, listar, editar y desactivar registros de clientes. | Alta | ✅ Implementado |
| **RF-03** | Registrar bicicletas indicando modelo, tipo/categoría y tarifa. | Alta | ✅ Implementado |
| **RF-04** | Consultar y listar catálogo de bicicletas disponibles. | Alta | ✅ Implementado |
| **RF-05** | Crear nuevos alquileres vinculando un cliente y una bicicleta. | Alta | ✅ Implementado |
| **RF-06** | Registrar automáticamente fecha inicial y estado "En curso". | Alta | ✅ Implementado |
| **RF-07** | Permitir la devolución de la bicicleta actualizando fecha y estado a "Devuelto". | Alta | ✅ Implementado |
| **RF-08** | Validar la existencia previa del cliente y bicicleta antes de registrar alquiler. | Alta | ✅ Implementado |
| **RF-09** | Exponer Endpoints RESTful JSON para todas las entidades. | Alta | ✅ Implementado |
| **RF-10** | Interfaz Web reactiva para administración completa de alquileres. | Alta | ✅ Implementado |

 Requerimientos No Funcionales
* **RNF-01 (Arquitectura):** Backend estricto desacoplado en 4 capas sin llamadas directas a `DbContext` desde la API.
* **RNF-02 (Persistencia):** Uso de **SQL Server** administrado mediante **Entity Framework Core**.
* **RNF-03 (Protocolo):** Intercambio de datos estructurado en **JSON** con respuestas HTTP normalizadas (`200 OK`, `201 Created`, `400 BadRequest`, `404 NotFound`).
* **RNF-04 (Frontend Independiente):** Cliente **Blazor WebAssembly** ejecutado de manera autónoma consumiendo la API mediante HTTP.
* **RNF-05 (Validaciones):** Uso de *Data Annotations* en los DTOs de entrada para asegurar integridad de datos.

---

 7. Documentación de Endpoints REST (API)

### Bicicletas (`/api/bikes`)
* `GET /api/bikes` - Obtener catálogo completo.
* `GET /api/bikes/{id}` - Obtener detalle de una bicicleta por ID.
* `POST /api/bikes` - Registrar una nueva bicicleta.
* `PUT /api/bikes/{id}` - Actualizar datos de bicicleta.
* `DELETE /api/bikes/{id}` - Desactivar/eliminar una bicicleta.

### Clientes (`/api/customers`)
* `GET /api/customers` - Listar todos los clientes registrados.
* `POST /api/customers` - Crear un nuevo cliente.
* `PUT /api/customers/{id}` - Modificar cliente.

### Alquileres (`/api/rentals`)
* `GET /api/rentals` - Listar historial de alquileres con clientes y bicicletas vinculadas.
* `POST /api/rentals` - Registrar préstamo de bicicleta.
* `PUT /api/rentals/{id}/return` - Procesar la devolución en tiempo real.

---

 8. Guía de Configuración y Ejecución Local

### Prerrequisitos
* [.NET 8.0 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) instalado.
* [SQL Server Express / LocalDB](https://www.microsoft.com/sql-server) en ejecución.
* Visual Studio 2022 (con carga de trabajo *ASP.NET y desarrollo web*).

### Pasos para Clonar y Ejecutar

1. **Clonar el repositorio:**
   ```bash
   git clone https://github.com/TuUsuario/BikeRentalSystem.git
   cd BikeRentalSystem
   ```

2. **Configurar la cadena de conexión:**
   Revisar la clave `ConnectionStrings:DefaultConnection` en `BikeRental.Api/appsettings.json` para apuntar a su instancia local de SQL Server:
   ```json
   "ConnectionStrings": {
     "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=BikeRentalDb_0989;Trusted_Connection=True;MultipleActiveResultSets=true"
   }
   ```

3. **Aplicar Migraciones de Base de Datos:**
   ```bash
   dotnet ef database update --project BikeRental.Infrastructure --startup-project BikeRental.Api
   ```

4. **Ejecutar la API Backend y el Frontend:**
   * En Visual Studio, configurar **Inicio Múltiple** (*Multiple Startup Projects*):
     * `BikeRental.Api` (Start)
     * `BikeRental.Web` (Start)
   * O por consola:
     ```bash
     # Terminal 1: Backend API
     dotnet run --project BikeRental.Api

     # Terminal 2: Frontend Blazor
     dotnet run --project BikeRental.Web
     ```

---

 9. Estructura del Repositorio

```text
BikeRentalSystem/
│
├── src/
│   ├── BikeRental.Domain/         # Entidades, Enums, BaseEntity (POO)
│   ├── BikeRental.Application/    # DTOs, interfaces, lógica de negocio
│   ├── BikeRental.Infrastructure/ # DbContext, Migraciones EF Core, Repositorios
│   ├── BikeRental.Api/            # Controladores REST API
│   └── BikeRental.Web/            # Frontend Blazor WebAssembly (Y2K Retro UI)
│
├── docs/                          # Diagramas y documentación complementaria
├── BikeRentalSystem.sln            # Archivo de solución Visual Studio
└── README.md                      # Documentación del proyecto
```
## 🧪 Pruebas Automatizadas con Selenium (QA)

Este repositorio incluye la suite de pruebas automatizadas End-to-End (E2E) desarrolladas en **C#** con **Selenium WebDriver** para validar las funcionalidades principales del sistema **BikeRental**.

### Tecnologías utilizadas
* **C# / .NET**
* **Selenium WebDriver** (Google Chrome / ChromeDriver)
* **Reporte HTML personalizado** con evidencias visuales automáticas

### Alcance de las pruebas
Se automatizaron **15 escenarios de prueba** distribuidos en **5 Historias de Usuario** (`HU-01` a `HU-05`), cubriendo para cada una:
1. **Camino feliz** (flujo principal esperado).
2. **Prueba negativa** (validación de errores y datos inválidos).
3. **Prueba de límites** (valores frontera y restricciones de longitud/rango).

### Ubicación de evidencias
* **Código fuente de pruebas:** `BikeRental.SeleniumTests/Program.cs`
* **Reporte consolidado:** `BikeRental.SeleniumTests/Reportes/ReportePruebas.html`
* **Capturas de pantalla:** `BikeRental.SeleniumTests/Capturas/`
---

# Documentación Técnica: API REST

**Autor:** Lorenzo (`a19949` — Entorno principal PRE: puertos `1994` / `4991`)  
**Repositorio GitHub:** [DWES_AA1](https://github.com/Lorenzoo195/DWES_AA1.git)  
**Imagen Docker Hub:** [`lorenzo080/c3-api:2.0`](https://hub.docker.com/r/lorenzo080/c3-api) *(también disponible `:1.0`)*  

---

## 1. Propósito y Dominio del Proyecto

**C3** es una API RESTful desarrollada sobre **ASP.NET Core (.NET 10)** orientada a la gestión integral de un comercio electrónico especializado en ropa técnica y equipamiento de montaña de alto rendimiento.

La plataforma gestiona el ciclo completo de negocio:
- Catálogo de prendas técnicas (categorías, impermeabilidad, stock y precios).
- Gestión de clientes y fidelización al club de montaña (`EsSocioClub`).
- Registro y procesamiento de pedidos con cálculo de totales y estado de pago.
- Detalle de líneas de pedido (relación `N:M` entre pedidos y prendas con congelación de precio unitario).
- Trazabilidad y seguimiento logístico de envíos asociados a cada pedido.

---

## 2. Tecnologías y Arquitectura

- **Framework:** .NET 10.0 (ASP.NET Core Web API).
- **Acceso a Datos:** **ADO.NET Puro** mediante `Microsoft.Data.SqlClient`, utilizando `SqlConnection`, `SqlCommand` y `SqlDataReader`, garantizando un control granular del rendimiento, transacciones y consultas SQL parametrizadas para prevenir inyecciones SQL.
- **Arquitectura en 4 Capas (Clean Architecture — solución `C3.slnx`):**
  - **`C3.Core` (Dominio):** Clase base `EntityBase`, las 5 entidades, DTOs de entrada/filtros e interfaces de repositorio (`IRepositoryBase<T>` + interfaces específicas). Sin dependencias externas.
  - **`C3.Infrastructure` (Persistencia):** Los 5 repositorios en ADO.NET puro y registro centralizado mediante `AddInfrastructureLayer(connectionString)` en `Extensions/ServiceExtension.cs`.
  - **`C3.Application` (Lógica de Negocio):** Servicios de aplicación (`PrendaService`, `ClienteService`, `PedidoService`, `EnvioService`, `LineaPedidoService`), mapeo automático con **AutoMapper** (`Mapping/MappingProfile.cs`) y registro mediante `AddApplicationLayer()`.
  - **`C3.Api` (Presentación):** Controladores delgados (*Skinny Controllers*), manejo global de errores mediante **`ExceptionMiddleware`** (`KeyNotFoundException` → `404`, `SqlException 547` → `400`/`409`, `Exception` → `500`), Swagger y configuración por entornos.
- **Seguridad en Swagger:** Swagger UI se habilita automáticamente en Desarrollo (`Development`) y Preproducción (`Staging`), pero queda deshabilitado en Producción (`Production`) mediante `if (!app.Environment.IsProduction())`.
- **Motor de Base de Datos:** **Microsoft SQL Server 2022** (edición Express) desplegado sobre contenedor Docker.
- **Contenedores y Orquestación:** 
  - `Dockerfile` con compilación multi-etapa (*multi-stage build*) y caché de capas NuGet sobre imágenes oficiales de .NET 10 SDK y Runtime Linux.
  - `.dockerignore` para excluir compilaciones locales (`bin/`, `obj/`), historial `.git/` y archivos `.env` con credenciales antes de construir la imagen.
  - `docker-compose.yml` para orquestar la API y la base de datos dentro de una red privada (`red_tienda`) con volúmenes persistentes aislados por entorno mediante `COMPOSE_PROJECT_NAME`.
- **Control de Versiones y Metodología:**
  - Metodología **GitFlow** con ramas troncales (`main`, `develop`) y ramas de trabajo (`feature/entities`, `feature/dtos`, `feature/database-setup`, `feature/repositories`, `feature/controller`).
  - **GitHub Actions:** Pipeline de Integración Continua (`.github/workflows/ci.yml`) con versiones fijadas de runner (`ubuntu-24.04`) y SDK (`10.0.401`) para compilar y validar la imagen de Docker en cada push o pull request a `main` o `develop`.

---

## 3. Estrategia de Entornos y Puertos (Twelve-Factor App)

Siguiendo las buenas prácticas industriales de la metodología **Twelve-Factor App** (Factores III, V y X: configuración desacoplada del código fuente, artefacto único inmutable y paridad estricta entre entornos), la aplicación cuenta con **2 entornos Docker aislados** mediante `COMPOSE_PROJECT_NAME` (**PRE** y **PRO**), reutilizando la misma imagen publicada en Docker Hub (`lorenzo080/c3-api:2.0`), además de un perfil local **DEV** para depuración con `F5` conectado contra la base de datos de PRE (`4991`):

| Entorno | Archivo `.env` | Proyecto Docker | Puerto HTTP API | Puerto HTTPS API (Local) | Puerto BD Host | Perfil ASP.NET Core | Swagger UI |
| :--- | :--- | :--- | :--- | :--- | :--- | :--- | :--- |
| **DEV** (Depuración local `F5`) | *(Usa BD de PRE)* | — | `1993` | `7993` | `4991` (BD PRE) | `Development` | Activo (`https://localhost:7993/swagger`) |
| **PRE** (Preproducción - Principal) | `.env.pre` | `dwes-pre` | **`1994`** | **`7994`** | **`4991`** | `Staging` | Activo (**`http://localhost:1994/swagger`**) |
| **PRO** (Producción) | `.env.pro` | `dwes-pro` | `1995` | `7995` | `5991` | `Production` | Deshabilitado por seguridad |

### Convención de Puertos y Aislamiento:
- Cada entorno opera en una red privada Docker independiente con su propio volumen persistente de SQL Server (`dwes-pre_db_data` y `dwes-pro_db_data`), evitando colisiones de datos o credenciales.
- El entorno **PRE** (`1994` API / `4991` BD) actúa como entorno principal de integración y pruebas con Swagger habilitado.
- El entorno **PRO** (`1995` API / `5991` BD) replica la configuración de producción con credenciales dedicadas y Swagger deshabilitado.

---

## 4. Modelo Entidad-Relación

La base de datos relacional `TiendaRopaDb` implementa **5 entidades interconectadas** con restricciones de clave primaria, clave foránea y validaciones a nivel de motor (`CHECK` y `DEFAULT`):

```mermaid
erDiagram
    CLIENTE ||--o{ PEDIDO : "1:N (Realiza)"
    PEDIDO ||--o{ LINEAPEDIDO : "1:N (Contiene)"
    PRENDA ||--o{ LINEAPEDIDO : "1:N (Aparece en)"
    PEDIDO ||--o{ ENVIO : "1:N (Genera)"

    CLIENTE {
        int Id PK "IDENTITY(1,1)"
        string Nombre "NVARCHAR(100) NOT NULL"
        string Email "NVARCHAR(150) NOT NULL"
        bool EsSocioClub "BIT NOT NULL DEFAULT 0"
    }

    PRENDA {
        int Id PK "IDENTITY(1,1)"
        string Nombre "NVARCHAR(100) NOT NULL"
        string Categoria "NVARCHAR(50) NOT NULL"
        decimal Precio "DECIMAL(10,2) CHECK (Precio >= 0)"
        int Stock "INT CHECK (Stock >= 0)"
        bool EsImpermeable "BIT NOT NULL DEFAULT 0"
    }

    PEDIDO {
        int Id PK "IDENTITY(1,1)"
        string Codigo "NVARCHAR(50) NOT NULL"
        DateTime Fecha "DATETIME2 NOT NULL DEFAULT GETDATE()"
        decimal Total "DECIMAL(10,2) NOT NULL DEFAULT 0"
        bool Pagado "BIT NOT NULL DEFAULT 0"
        int ClienteId FK "NOT NULL"
    }

    LINEAPEDIDO {
        int Id PK "IDENTITY(1,1)"
        int Cantidad "INT NOT NULL CHECK (Cantidad > 0)"
        decimal PrecioUnitario "DECIMAL(10,2) NOT NULL CHECK (PrecioUnitario >= 0)"
        int PedidoId FK "NOT NULL"
        int PrendaId FK "NOT NULL"
    }

    ENVIO {
        int Id PK "IDENTITY(1,1)"
        string Empresa "NVARCHAR(50) NOT NULL"
        DateTime FechaEnvio "DATETIME2 NOT NULL DEFAULT GETDATE()"
        decimal Coste "DECIMAL(10,2) NOT NULL DEFAULT 0"
        bool Entregado "BIT NOT NULL DEFAULT 0"
        int PedidoId FK "NOT NULL"
    }
```

### Reglas de Integridad y Restricciones:
1. **Precios y Stocks Positivos:** Restricciones `CHECK (Precio >= 0)` y `CHECK (Stock >= 0)` en `Prendas`.
2. **Líneas de Pedido Válidas:** `CHECK (Cantidad > 0)` y `CHECK (PrecioUnitario >= 0)` en `LineasPedido`.
3. **Persistencia del Historial de Precios:** La entidad `LineaPedido` almacena su propio `PrecioUnitario` en el instante de compra, asegurando que futuras modificaciones en el precio del catálogo de prendas no alteren la contabilidad de pedidos pasados.

---

## 5. DTOs y Validación de Entrada

Para desacoplar el modelo de dominio interno de las solicitudes externas y evitar ataques de asignación masiva (*Over-Posting*), la API implementa **Data Transfer Objects (DTOs)** en la capa de transporte:

- **`CreatePrendaDto`:** `Nombre`, `Categoria`, `Precio`, `Stock`, `EsImpermeable`.
- **`CreateClienteDto`:** `Nombre`, `Email`, `EsSocioClub`.
- **`CreatePedidoDto`:** `Codigo`, `Total`, `Pagado`, `ClienteId`.
- **`CreateLineaPedidoDto`:** `Cantidad`, `PrecioUnitario`, `PedidoId`, `PrendaId`.
- **`CreateEnvioDto`:** `Empresa`, `FechaEnvio`, `Coste`, `Entregado`, `PedidoId`.

### Validaciones con Data Annotations:
- `[Required]`: Campos obligatorios en todas las entidades.
- `[StringLength(100)]`: Control de longitud de cadenas de texto.
- `[Range(0.01, 10000.00)]`: Rango válido para precios y costes.
- `[Range(1, 1000)]`: Rango válido para cantidades y existencias.
- `[EmailAddress]`: Validación estricta del formato de correo electrónico.
- **Manejo en Controlador:** Todos los métodos de creación y actualización validan explícitamente `ModelState.IsValid`, respondiendo con código HTTP `400 Bad Request` y el desglose de errores de validación.

---

## 6. Endpoints y Operaciones de la API

La API ofrece operaciones completas de lectura, creación, actualización y borrado (CRUD), junto con filtros, ordenación y recursos anidados:

### 6.1. Prendas (`/api/prenda`)
- `GET /api/prenda`: Listado completo con filtros opcionales por query string:
  - `?categoria=Chaquetas`: Filtra por categoría.
  - `?esImpermeable=true`: Filtra prendas impermeables.
  - `?precioAscendente=true|false`: Ordena por precio ascendente o descendente.
- `GET /api/prenda/{id}`: Obtiene una prenda por su ID (`200 OK` o `404 Not Found`).
- `GET /api/prenda/estadisticas`: **Endpoint Estadístico / Agregado**. Calcula total de prendas, stock acumulado, precio medio, máximo, mínimo y recuento agrupado por categoría.
- `POST /api/prenda`: Crea una nueva prenda validando el DTO (`201 CreatedAtAction`).
- `PUT /api/prenda/{id}`: Actualiza una prenda existente (`204 NoContent`).
- `DELETE /api/prenda/{id}`: Elimina una prenda del catálogo (`204 NoContent` o `409 Conflict` si está referenciada en líneas de pedido).

### 6.2. Clientes (`/api/cliente`)
- `GET /api/cliente`: Listado con filtro opcional `?esSocio=true|false`.
- `GET /api/cliente/{id}`: Obtiene el cliente por su ID.
- `POST /api/cliente`: Alta de nuevo cliente validando DTO.
- `PUT /api/cliente/{id}`: Actualización de datos del cliente.
- `DELETE /api/cliente/{id}`: Baja de cliente (`409 Conflict` si tiene pedidos asociados).
- `GET /api/cliente/{id}/pedidos`: **Recurso Relacionado Anidado**. Consulta todos los pedidos realizados por el cliente indicado.

### 6.3. Pedidos (`/api/pedido`)
- `GET /api/pedido`: Listado de pedidos con filtros opcionales:
  - `?pagado=true|false`: Filtrar pedidos abonados o pendientes.
  - `?masRecientesPrimero=true|false`: Ordenación cronológica por fecha.
- `GET /api/pedido/{id}`: Detalle de cabecera de pedido.
- `GET /api/pedido/estadisticas`: **Endpoint Estadístico / Agregado**. Calcula total de pedidos, facturación acumulada, importe medio, máximo, mínimo y recuento de pedidos pagados frente a pendientes.
- `POST /api/pedido`: Creación de pedido (`400 Bad Request` si `ClienteId` no existe).
- `PUT /api/pedido/{id}`: Actualización de estado o totales.
- `DELETE /api/pedido/{id}`: Cancelación de pedido (`409 Conflict` si tiene líneas o envíos asociados).
- `GET /api/pedido/{id}/lineaspedido`: Consulta las líneas de compra asociadas al pedido.
- `GET /api/pedido/{id}/envios`: Consulta los envíos logísticos asignados al pedido.

### 6.4. Envíos (`/api/envio`) y Líneas de Pedido (`/api/lineapedido`)
- `GET /api/envio`: Listado de envíos con filtro opcional `?entregado=true|false`, más operaciones `GET /{id}`, `POST`, `PUT /{id}` y `DELETE /{id}`.
- `GET /api/lineapedido/{id}`, `POST /api/lineapedido` y `DELETE /api/lineapedido/{id}` para gestión individual de líneas de pedido.

### 6.5. Manejo Global de Excepciones (`ExceptionMiddleware`)
- **`KeyNotFoundException` → `404 Not Found`:** Lanzada desde los servicios de `C3.Application` cuando un recurso no existe.
- **`SqlException 547` → `400 Bad Request` / `409 Conflict`:** En operaciones `POST`/`PUT` con clave foránea inexistente devuelve `400 Bad Request`; en operaciones `DELETE` con registros hijos dependientes devuelve `409 Conflict`.
- **`Exception` → `500 Internal Server Error`:** Respuesta JSON controlada sin exponer detalles internos del servidor.

### 6.6. Colección de Postman
El proyecto incluye la colección lista para importar en **[Postman/C3.postman_collection.json](../Postman/C3.postman_collection.json)** organizada en 6 carpetas (las 5 entidades + pruebas de validación y errores `400`/`404`/`409`). Utiliza la variable de colección `{{baseUrl}}` configurada por defecto en `http://localhost:1994` (PRE), fácilmente intercambiable a `http://localhost:1995` (PRO) o `https://localhost:7993` (DEV).

---

## 7. Guía de Ejecución y Despliegue

La solución admite dos modalidades de trabajo perfectamente armonizadas:

### Modalidad 1: Orquestación Completa con Docker Compose (Recomendada)

Esta modalidad levanta la API y la base de datos en contenedores Linux idénticos a los de producción:

1. **Clonar el repositorio y situarse en la raíz:**
   ```powershell
   git clone https://github.com/Lorenzoo195/DWES_AA1.git
   cd DWES_AA1
   ```

2. **Descargar la imagen desde Docker Hub y levantar PRE (Puertos 1994 / 4991):**
   La imagen oficial de la API está publicada en Docker Hub como **`lorenzo080/c3-api:2.0`**. Para descargarla y arrancar los servicios directamente sin compilar localmente:
   ```powershell
   docker compose --env-file .env.pre pull
   docker compose --env-file .env.pre up -d
   ```
   *(Para levantar el entorno de Producción PRO en los puertos `1995` / `5991`, con Swagger deshabilitado):*
   ```powershell
   docker compose --env-file .env.pro up -d
   ```

3. **Inicializar la Base de Datos (Solo la primera vez por entorno):**
   - Abrir el archivo `DB/createDB.sql` en Visual Studio Code.
   - Conectar con la extensión *SQL Server (mssql)* utilizando:
     - **En PRE:** Server `localhost`, Port `4991`, User `sa`, Password `YourPassword123!`, *Trust server certificate* activado.
     - **En PRO:** Server `localhost`, Port `5991`, User `sa`, Password `ProdSuperSecurePass2026!`, *Trust server certificate* activado.
   - Seleccionar todo (`Ctrl + A`) y ejecutar el script (**Execute Query** / `Ctrl + Shift + E`). Creará la base de datos `TiendaRopaDb`, las 5 tablas limpias y los 3 registros de prueba para cada una de las entidades.

4. **Acceder a la Documentación Interactiva (Swagger UI):**
   Abrir en el navegador:
   ```
   http://localhost:1994/swagger
   ```

5. **Recompilar tras modificar código:**
   ```powershell
   docker compose --env-file .env.pre up -d --build
   ```

---

### Modalidad 2: Desarrollo y Depuración Local en Visual Studio Code / Terminal

Esta modalidad permite ejecutar la API directamente sobre Windows con soporte de depuración con puntos de interrupción (`F5`) o ejecución mediante la CLI de .NET, conectando contra la base de datos en Docker:

1. **Asegurar que la base de datos de PRE está encendida en Docker (`4991`):**
   ```powershell
   docker compose --env-file .env.pre up -d db
   ```
   *(No es necesario levantar el contenedor de la API para depurar en local).*

2. **Opción 2A — Depuración con Visual Studio Code (`F5`):**
   - Pulsar `Ctrl + Shift + D` (panel *Run and Debug*).
   - Seleccionar en el desplegable superior el perfil deseado:
     - **`DEV`**: Escucha en `https://localhost:7993` y `http://localhost:1993`
     - **`PRE`**: Escucha en `https://localhost:7994` y `http://localhost:1994`
     - **`PRO`**: Escucha en `https://localhost:7995` y `http://localhost:1995` *(Swagger deshabilitado)*
   - Pulsar `F5`. VS Code compilará, iniciará el proceso con depurador y abrirá automáticamente el navegador en Swagger (en `DEV` y `PRE`).

3. **Opción 2B — Ejecución por consola con `dotnet run`:**
   ```powershell
   # Ejecutar en perfil Desarrollo (recomendado en local para no chocar con Docker)
   dotnet run --project C3.Api --launch-profile DEV

   # Ejecutar en perfil Preproducción
   dotnet run --project C3.Api --launch-profile PRE

   # Ejecutar en perfil Producción
   dotnet run --project C3.Api --launch-profile PRO
   ```

4. **Ajuste Técnico en Producción (`appsettings.Production.json`):**
   Para permitir que VS Code y los monitores capturen la dirección de enlace en producción sin romper la directiva de logs silenciosos (`Warning`), se habilitó la categoría de ciclo de vida del servidor:
   ```json
   {
     "Logging": {
       "LogLevel": {
         "Default": "Warning",
         "Microsoft.AspNetCore": "Warning",
         "Microsoft.Hosting.Lifetime": "Information"
       }
     }
   }
   ```

---

## 8. Mini-guía de uso rápido (Comandos del día a día)

Resumen de los comandos habituales para operar los entornos Docker y depurar en local sin conflictos de puertos:

| ¿Qué quieres hacer? | Comando |
| :--- | :--- |
| **Descargar imagen desde Docker Hub y levantar PRE** | `docker compose --env-file .env.pre pull` y `docker compose --env-file .env.pre up -d` |
| **Recompilar localmente y levantar PRE** (API `1994` + BD `4991`) | `docker compose --env-file .env.pre up -d --build` |
| **Levantar PRO completo** (API `1995` sin Swagger + BD `5991`) | `docker compose --env-file .env.pro up -d` |
| **Publicar nueva versión en Docker Hub** | `docker build -t lorenzo080/c3-api:2.0 .` y `docker push lorenzo080/c3-api:2.0` |
| **Parar un entorno SIN borrar datos** (conserva el volumen SQL) | `docker compose --env-file .env.pre down` |
| **Parar y BORRAR la BD de un entorno** (empezar de cero) | `docker compose --env-file .env.pro down -v` |
| **Ver contenedores encendidos / todos (incluidos parados)** | `docker ps` / `docker ps -a` |
| **Arrancar o parar un contenedor concreto (equivalente a Play/Stop)** | `docker start dwes-pre-db-1` / `docker stop dwes-pre-api-1` |
| **Arrancar o parar solo un servicio con Compose (`db` o `api`)** | `docker compose --env-file .env.pre up -d db` / `stop api` |
| **Ver los logs de la API o de SQL Server** | `docker logs dwes-pre-api-1` *(o `dwes-pre-db-1`)* |
| **Arrancar en local por consola sin chocar con Docker** | `dotnet run --project C3.Api --launch-profile DEV` |

> **Nota (`docker start` vs `docker run`):** `docker run` crea un contenedor nuevo desde cero a partir de una imagen; para encender un contenedor ya existente que está parado se usa `docker start <nombre_o_id>` (y `docker stop <nombre_o_id>` para pararlo).

### Regla rápida para evitar conflictos de puertos:
- **Si vas a depurar con `F5` en VS Code:** elige el perfil **`DEV`** (`https://localhost:7993/swagger`), que apunta a la BD de PRE (`4991`) y nunca choca con la API de Docker (`1994`).
- **Si quieres probar la API en Docker:** entra directamente a `http://localhost:1994/swagger` (en PRE) o `http://localhost:1995/api/Prenda` (en PRO, donde Swagger está cerrado).

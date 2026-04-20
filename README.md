# StockMaster Pro - API de Gestión de Inventario

StockMaster Pro es una Web API robusta desarrollada con **.NET 8**, diseñada bajo los principios de **Clean Architecture** y **CQRS**. Este proyecto implementa estándares de la industria para asegurar un código mantenible, desacoplado y altamente testeable.

## 🚀 Tecnologías y Patrones

Este proyecto demuestra el dominio de las siguientes herramientas:

* **Arquitectura:** Clean Architecture (Capas: Domain, Application, Infrastructure, API).
* **Patrón Mediator:** Implementado con **MediatR** para desacoplar controladores de la lógica de negocio.
* **CQRS:** Segregación de responsabilidades de lectura (Queries) y escritura (Commands).
* **Acceso a Datos:** **Entity Framework Core 8** con SQL Server.
* **Mapeo de Objetos:** **AutoMapper** para la transformación entre Entidades y DTOs.
* **Validación:** **FluentValidation** para reglas de negocio consistentes en la entrada de datos.
* **Resiliencia:** Middleware de Manejo Global de Excepciones para respuestas estandarizadas.
* **Documentación:** Swagger / OpenAPI.

## 🏗️ Estructura de la Solución

- **Domain:** Entidades de negocio e interfaces de repositorio (Core).
- **Application:** Lógica de negocio, DTOs, Handlers de MediatR y Mappings.
- **Infrastructure:** Persistencia de datos, DbContext y acceso a base de datos.
- **Api:** Capa de presentación, controladores (Skinny Controllers) y Middleware.

## 🔧 Configuración e Instalación

1.  **Clonar el repositorio:**
    ```bash
    git clone [https://github.com/TU_USUARIO/StockMaster.git](https://github.com/TU_USUARIO/StockMaster.git)
    ```
2.  **Configurar la Base de Datos:** Actualiza la cadena de conexión `DefaultConnection` en `appsettings.json` dentro del proyecto **StockMaster.Api**.
3.  **Aplicar Migraciones:**
    ```bash
    dotnet ef database update --project StockMaster.Infrastructure --startup-project StockMaster.Api
    ```
4.  **Ejecutar:**
    ```bash
    dotnet run --project StockMaster.Api
    ```

## 🛡️ Características Clave

-   **Validación Automática:** Los datos son filtrados por validadores antes de ser procesados.
-   **Manejo Global de Errores:** Cualquier falla en el servidor retorna un JSON estructurado con el código de estado correspondiente.
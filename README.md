# Follow Motors

Proyecto integrador de la Universidad Tecnológica de San Juan del Río (UTSJR).

Follow Motors es una aplicación web para administrar los servicios de un taller de motocicletas. El objetivo del proyecto es llevar un control de las citas, los clientes, las motocicletas y los trabajos realizados, además de permitir que el cliente consulte el avance de su servicio sin tener que acudir al taller.

[Acceder a Follow Motors](https://iokort.com/followmtrs/login) | [Tablero de Jira](https://iokort.atlassian.net/jira/software/projects/SCRUM/boards/1)

## Funcionamiento del sistema

El gerente registra al cliente y su motocicleta, crea su cuenta y administra la agenda del taller. Una vez que la motocicleta ingresa a servicio, el personal puede dar seguimiento al trabajo, registrar evidencias y controlar su entrega. El cliente puede consultar su expediente desde su teléfono.

| Perfil | Funciones |
| --- | --- |
| Director | Supervisión del taller, reportes y estadísticas generales. |
| Gerente | Registro de clientes y motocicletas, administración de cuentas, citas, validación de trabajos y estadísticas. |
| Mecánico | Consulta de trabajos asignados, registro de avances, evidencias, entregas y estadísticas propias. |
| Cliente | Consulta de su expediente, motocicletas y seguimiento de servicios. |

El sistema está enfocado en los servicios de taller, no en la venta de motocicletas. Las cuentas de clientes se generan desde el panel del gerente. La comunicación por WhatsApp se realiza mediante mensajes editables que el personal envía manualmente.

## Tecnologías

- C# y ASP.NET Core con .NET 10 para la API.
- Angular, Ionic y TypeScript para la interfaz web adaptable a dispositivos móviles.
- MySQL para el almacenamiento de información.
- MediatR para la comunicación entre las solicitudes de la API y sus handlers.
- GitHub para el control de versiones y Jira para la administración del proyecto.

## Arquitectura del proyecto

El backend está dividido en cuatro capas:

| Capa | Responsabilidad |
| --- | --- |
| API | Controllers, endpoints y recepción de solicitudes HTTP. |
| Application | Casos de uso, comandos, consultas, handlers y validadores. |
| Domain | Entidades, reglas de negocio y contratos del dominio. |
| Infrastructure | Repositorios, conexión a MySQL y transacciones. |

Utilizamos CQRS para separar las operaciones de consulta de las operaciones que modifican información. Los controllers reciben las solicitudes y las envían mediante MediatR; los handlers ejecutan los casos de uso y utilizan las interfaces de los repositorios para acceder a los datos.

Aplicamos los principios SOLID mediante la separación de responsabilidades y la inyección de dependencias. De esta forma, los casos de uso no dependen directamente de la implementación de MySQL.

En el frontend utilizamos MVVM para separar las vistas, el estado de la interfaz y la comunicación con la API. Los servicios de Angular realizan las solicitudes HTTP.

## Estructura del repositorio

```text
backend/          API, Application, Domain, Infrastructure y pruebas
frontend/         Aplicación Angular e Ionic
database/         Esquema y scripts SQL
documentacion/    Documentación técnica y del proyecto
scripts/          Herramientas de verificación
.github/          Flujos de integración continua
```

## Instalación y ejecución

Requisitos: .NET SDK 10, Node.js 22.16 o superior y MySQL 8.

### Base de datos

Para una instalación nueva, ejecutar [INSTALAR_TODO.sql](database/sql/INSTALAR_TODO.sql) en MySQL Workbench. El esquema contiene 20 tablas.

Si ya existe una base de datos del proyecto, realizar un respaldo y consultar las instrucciones de actualización en la [documentación técnica](documentacion/AUDITORIA_V9_1_PULIDA.md). No ejecutar el instalador completo sobre una base existente.

### Backend

Desde la raíz del repositorio, configurar la conexión con los datos locales de MySQL:

```powershell
dotnet user-secrets set "ConnectionStrings:FollowMotors" "Server=localhost;Port=3306;Database=follow_motors_v4_dev;User ID=TU_USUARIO;Password=TU_CONTRASENA;" --project backend/src/FollowMotors.Api/FollowMotors.Api.csproj
dotnet restore backend/src/FollowMotors.Api/FollowMotors.Api.csproj
dotnet run --project backend/src/FollowMotors.Api/FollowMotors.Api.csproj --launch-profile http
```

### Frontend

En otra terminal:

```powershell
cd frontend
npm install
npm start
```

Abrir http://localhost:4200/login e iniciar sesión con una cuenta registrada.

## Pruebas

```powershell
dotnet run --project backend/tests/FollowMotors.UnitTests/FollowMotors.UnitTests.csproj
python scripts/verificar_arquitectura.py
cd frontend
npm test
npm run build
```

La [integración continua](https://github.com/iokort/Follow-Motors/actions/runs/46655479469) incluye pruebas del backend y frontend, compilación, verificación de arquitectura y comprobaciones de MySQL. Estas pruebas no sustituyen las pruebas de aceptación con usuarios.

## Organización del equipo

| Integrante | Área de desarrollo |
| --- | --- |
| Kurt Cobain Vázquez Sánchez | Application, Domain e integración |
| Gael Lora Hernández | API y controllers |
| Aaron Trejo Hernández | Infrastructure y MySQL |
| Víctor Fernando Olivares Heredia | Frontend Angular e Ionic |

El proyecto se organizó mediante Scrum, con épicas, historias de usuario y tareas registradas en Jira. Utilizamos ramas por funcionalidad y Pull Requests para integrar los cambios en la rama principal.

## Documentación

- [Documentación técnica y seguimiento del proyecto](documentacion/ENTREGA_FINAL.md)
- [Backlog de Jira](https://iokort.atlassian.net/browse/SCRUM)
- [Ramas del repositorio](https://github.com/iokort/Follow-Motors/branches)
- [Pull Requests](https://github.com/iokort/Follow-Motors/pulls?q=is%3Apr)

La entrega corresponde a una aplicación web responsiva; no incluye un APK nativo.

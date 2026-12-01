# Follow Motors — V9.3 Ionic y SOLID

**Entrega final:** [Documentación técnica, estrategia de ramas y cronología del proyecto](documentacion/ENTREGA_FINAL.md) · [Seguimiento en Jira (SCRUM-35)](https://iokort.atlassian.net/browse/SCRUM-35) · [Sitio web](https://iokort.com/followmtrs/login).

Limpieza incremental sobre V9 y centrado de la foto del cliente. Lee [AUDITORIA_V9_1_PULIDA.md](documentacion/AUDITORIA_V9_1_PULIDA.md). Conserva evidencias, entregas y estadísticas de los cuatro perfiles. Si V9 ya funciona, no necesitas ejecutar nuevas migraciones.

## Base existente (recomendado)

1. Haz un respaldo de `follow_motors_v4_dev` en MySQL Workbench (Server → Data Export, Dump Structure and Data, Export to Self-Contained File).
2. Ejecuta `database/sql/17_verificar_v8.sql` (solo diagnóstico). Si falta `citas.tipo_servicio`, ejecuta `database/sql/16_actualizar_v7_1.sql`. Añade `citas.tipo_servicio` si falta, sin eliminar citas ni modificar garantías. Las citas antiguas quedan como GENERAL (1 punto). Puedes clasificarlas al reprogramarlas, lo que vuelve la cita a PROGRAMADA.
3. Ejecuta `database/sql/18_actualizar_v9.sql` después del respaldo. Añade columnas de evidencia y entrega, sin eliminar registros.
4. Si faltaba alguna corrección anterior, consulta `15_verificar_v7.sql` y `14_actualizar_v6.sql`. No ejecutes `INSTALAR_TODO.sql` sobre la base existente. Si vas a crear una base nueva, el instalador actualizado ya contiene `tipo_servicio`; después puedes cargar el catálogo opcional `11_catalogo_fotos_opcional.sql`.

## Ejecutar en Windows

Requisitos: SDK .NET 10, Node.js 22.16 o posterior (24 recomendado), MySQL 8.x. Se mantienen versiones de dependencias y cookie de sesión de la base V5 Pulida. No se incluyen contraseñas ni archivos de configuración con secretos.

En PowerShell, desde la carpeta raíz:

```powershell
# Si ya tenías user-secrets, comprueba la configuración sin compartir tu contraseña.
dotnet restore .\backend\src\FollowMotors.Api\FollowMotors.Api.csproj
dotnet build .\backend\src\FollowMotors.Api\FollowMotors.Api.csproj
dotnet run --project .\backend\src\FollowMotors.Api\FollowMotors.Api.csproj --launch-profile http
```

Si falta la conexión, configúrala localmente sustituyendo los valores de ejemplo por tus datos (no envíes las credenciales a terceros):

```powershell
dotnet user-secrets set "ConnectionStrings:FollowMotors" "Server=localhost;Port=3306;Database=follow_motors_v4_dev;User ID=TU_USUARIO;Password=TU_CONTRASENA;" --project .\backend\src\FollowMotors.Api\FollowMotors.Api.csproj
```

Segunda terminal (la primera instalación actualiza package-lock.json con Ionic; después se puede usar npm ci):

```powershell
cd frontend
npm install
npm test
npm run build
npm start
```

Entra a `http://localhost:4200/login` con tu cuenta de gerente existente. El gerente con permisos entra directamente a **Clientes y cuentas** (`/clientes`). En el menú lateral abre **Agenda de Taller** (`/agenda`). El panel privado conserva `/cliente`. El gerente puede crear una cuenta de mecánico y aprobar trabajos desde `/validaciones`; el mecánico entra a `/mecanico`.

Pruebas adicionales (requieren SDK .NET y Python respectivamente):

```powershell
dotnet run --project .\backend\tests\FollowMotors.UnitTests\FollowMotors.UnitTests.csproj
python .\scripts\verificar_arquitectura.py
```

## Reportes y director

El mecánico tiene `/mis-estadisticas`, el gerente `/estadisticas`, y el director `/director`. Para crear el primer director localmente:

```powershell
dotnet run --project .\backend\src\FollowMotors.Api\FollowMotors.Api.csproj --launch-profile http -- --crear-director director@followmotors.local
```

La consola solicita nombre y contraseña oculta. Ver instrucciones en el documento V9.

## Estado de verificación

La versión V9.3 se integró en main mediante [PR #58](https://github.com/iokort/Follow-Motors/pull/58) y [PR #64](https://github.com/iokort/Follow-Motors/pull/64). La [ejecución 172 de GitHub Actions](https://github.com/iokort/Follow-Motors/actions/runs/46655479469) del 1 de diciembre de 2026 aprobó las compilaciones .NET 10 y Angular/Ionic, pruebas de dominio y aplicación, 28 pruebas Node, verificación de arquitectura, instalación del esquema MySQL de 20 tablas, prueba transaccional y comprobación HTTP. La validación automatizada no sustituye las pruebas funcionales completas con datos y perfiles autorizados.

## Cierre de la entrega académica

Al 1 de diciembre de 2026 las 40 incidencias de Jira están en Finalizado, con disposiciones documentadas según implementación, alcance limitado o cierre administrativo. Sprint 0 cerrado en la fecha real de cierre. El [acceso web publicado](https://iokort.com/followmtrs/login) abre la pantalla de inicio de sesión. La comprobación pública no implica la aceptación funcional de las sesiones privadas. Los cuatro perfiles operativos son director, gerente, mecánico y cliente; la comunicación por WhatsApp se inicia manualmente desde la aplicación y no incluye envío automático. La versión se entrega como web adaptable, no como APK.

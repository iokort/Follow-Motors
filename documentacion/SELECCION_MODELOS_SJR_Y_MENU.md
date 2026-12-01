# Registro CFMOTO — Agencias, catalogo visual y menu

## Que cambiamos

- **Procedencia:** ahora dice «Agencia CFMOTO SJR (San Juan del Rio)» u «Otra agencia CFMOTO». Si es otra agencia se solicita el nombre. La marca CFMOTO es fija.
- **Familias y modelos:** la lista de 24 modelos se toma de `frontend/src/app/shared/datos/catalogo-visual.ts`, extraida de `modelos-unidades.js` del ZIP de referencia. Esta lista es exclusivamente para navegar y ver fotografias, no son IDs de base de datos.
- **Colores/variantes:** NO hay otro desplegable. Las fotos se muestran en miniaturas bajo la seleccion de modelo. La miniatura elegida actualiza la vista previa. Si el modelo no tiene fotos, pueden elegirse las variantes activas de MySQL mediante botones de texto.
- **Guardado:** solo habilitado cuando el modelo, la variante si aplica y el plan existen y estan activos en MySQL. No se inventan IDs ni se guardan fotos como registros ficticios.
- **Menu:** componente de presentacion compartido `features/navegacion/estructura/`; muestra Inicio y Registrar Moto como rutas funcionales, y los futuros modulos deshabilitados. No se ha construido agenda, servicios ni dashboards.

## Por que salia vacio «Selecciona un modelo»

Antes, el frontend construia todas las opciones exclusivamente de `GET /api/registro/catalogo`, cuyos modelos vienen de `modelos_cfmoto` en MySQL. Si esa tabla esta vacia (o sus registros estan inactivos) el desplegable no tenia opciones, incluso teniendo fotografias.

Ahora se pueden explorar las 5 familias y los 24 modelos aunque la base no tenga modelos. Para **guardar** uno, debes activar el catalogo real de MySQL. Para diagnosticarlo, ejecuta en MySQL Workbench:

`database/sql/12_diagnostico_catalogo_registro.sql`

Si `Modelos activos` es 0, revisa los nombres y ejecuta una sola vez, bajo tu supervision:

`database/sql/11_catalogo_fotos_opcional.sql`

Este script utiliza `INSERT IGNORE` y las restricciones existentes; no recrea la base. Si `Planes activos` es 0, primero comprueba si las semillas iniciales del plan `CFMOTO_2026_V1` ya existen. **No ejecutes** `00_crear_base.sql`, `INSTALAR_TODO.sql` o `05_catalogos_iniciales.sql` sobre una base existente sin revisarlos; el primero puede recrear estructura, y el ultimo incluye roles y permisos que pueden estar presentes.

## Separacion SOLID / MVVM / CQRS

| Archivo/capa | Responsabilidad |
|---|---|
| `shared/datos/catalogo-visual.ts` | Familias, modelos, correspondencia modelo-foto, sin HTTP ni SQL |
| `modelos-vista/registro.viewmodel.ts` | Seleccion y estado de pantalla, validaciones UI |
| `vistas/registro.component.html/css/ts` | Interfaz, estilos, vista; sin acceso a datos |
| `features/navegacion/estructura` | Menu compartido y navegacion |
| `servicios/registro-api.service.ts` | Peticiones HTTP al backend |
| Application (C#) | Commands, Queries, Validators, Handlers; valida reglas |
| Infrastructure (C#) | Consultas y transacciones MySQL; unico sitio de SQL |
| `database/sql` | Scripts manuales independientes de la API |

El contrato `moto.origen` de la API sigue utilizando `PRINCIPAL` o `OTRA_AGENCIA`; `PRINCIPAL` **se interpreta actualmente como la agencia CFMOTO SJR**. En la base V4 el valor heredado del ENUM es `FOLLOW_MOTORS`. No se cambia silenciosamente el ENUM existente para no romper registros previos. Si cambian los convenios de agencias, ese codigo de persistencia debera migrarse explicitamente. La garantia para SJR mantiene el estado inicial `VIGENTE`; para una moto de otra agencia CFMOTO se guarda `PENDIENTE_REVISION`.

## Como iniciar el codigo descargado

El ZIP nuevo se entrega **sin carpeta intermedia**: al extraerlo veras `backend/`, `frontend/`, `database/` y `documentacion/`.

Backend (desde la raiz extraida):

```powershell
dotnet run --project .\backend\src\FollowMotors.Api\FollowMotors.Api.csproj --launch-profile http
```

Frontend (en otra terminal):

```powershell
cd .\frontend
npm ci
npm start
```

Abre `http://localhost:4200/login`, inicia sesion con tu cuenta existente y ve a **Registrar Moto**.

## Pruebas manuales fundamentales

1. Abrir Inicio y Registro desde el menu. Los apartados futuros no deben navegar.
2. Elegir una familia: debe haber opciones en el selector de modelos y miniaturas incluso si MySQL tiene cero modelos.
3. Elegir `NK > 300NK`: deben aparecer dos fotos y la vista previa cambiar al pulsarlas.
4. Seleccionar un modelo que solo tenga referencia visual (no esta en MySQL): el guardado no debe habilitarse.
5. Activar/catalogar el modelo y la variante en MySQL; recargar y confirmar que puede seleccionarse para guardar.
6. Elegir «Otra agencia CFMOTO»: debe solicitar el nombre y mostrar `PENDIENTE DE REVISION`.
7. Elegir «Agencia CFMOTO SJR»: no debe pedir el nombre externo y debe mostrar `VIGENTE`.
8. Cliente nuevo: solo persiste junto con la motocicleta en una transaccion. Cliente existente: buscar por correo o FM-0001 y agregar moto.
9. Verificar VIN duplicado, plan 3/6/12, permisos de acceso y continuidad del Login.

**Validacion:** la integracion real debe probarse con tu MySQL. No se ha declarado una compilacion .NET realizada en este entorno.

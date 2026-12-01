# Matriz de planificación inicial — Follow Motors

**Periodo de referencia:** 15/10–26/11/2026 · **Registro:** propuesta retrospectiva de planeación, con actividades y responsabilidades previstas.

Esta matriz conserva la propuesta inicial y sus ventanas de planificación. El estado original de las actividades fue «por validar». La documentación vigente de la versión V9.3 y el cierre de las historias se consultan en [Entrega final V9.3](../documentacion/ENTREGA_FINAL.md) y [Jira](https://iokort.atlassian.net/browse/SCRUM-35).

| Semana | Periodo | Responsable | Aportación A | Aportación B | Tipo de registro |
|---|---|---|---|---|---|
| 1 | 2026-10-15 al 2026-10-21 | Kort (Backend e integración) | Diseñar contratos API REST y autenticación | Definir límites de Domain/Application/Infrastructure/Presentation | Propuesta |
| 1 | 2026-10-15 al 2026-10-21 | Gael (Datos y MySQL) | Identificar entidades del taller | Modelar clientes, usuarios y motocicletas | Propuesta |
| 1 | 2026-10-15 al 2026-10-21 | Fernando (Frontend e interfaz) | Identificar pantallas por rol | Diseñar navegación de acceso y sesión | Propuesta |
| 1 | 2026-10-15 al 2026-10-21 | Aarón (Requisitos y calidad) | Analizar alcance del Project Charter | Organizar RF-01 a RF-06 | Propuesta |
| 2 | 2026-10-22 al 2026-10-28 | Kort (Backend e integración) | Diseñar comandos y consultas CQRS | Proponer validaciones de entidades y casos de uso | Propuesta |
| 2 | 2026-10-22 al 2026-10-28 | Gael (Datos y MySQL) | Relacionar franjas y citas | Definir restricciones de integridad de expedientes | Propuesta |
| 2 | 2026-10-22 al 2026-10-28 | Fernando (Frontend e interfaz) | Especificar formularios de clientes | Especificar formulario de motocicletas | Propuesta |
| 2 | 2026-10-22 al 2026-10-28 | Aarón (Requisitos y calidad) | Definir historias de usuario y criterios | Crear matriz inicial de trazabilidad | Propuesta |
| 3 | 2026-10-29 al 2026-11-04 | Kort (Backend e integración) | Estructurar servicios de persistencia MySQL | Diseñar sesión JWT y protección por roles | Propuesta |
| 3 | 2026-10-29 al 2026-11-04 | Gael (Datos y MySQL) | Modelar atenciones y presupuestos | Diseñar tablas de órdenes, refacciones y garantías | Propuesta |
| 3 | 2026-10-29 al 2026-11-04 | Fernando (Frontend e interfaz) | Diseñar calendario y gestión de citas | Definir estados de carga, error y vacío | Propuesta |
| 3 | 2026-10-29 al 2026-11-04 | Aarón (Requisitos y calidad) | Revisar reglas operativas de cita y recepción | Definir casos de prueba de identidad | Propuesta |
| 4 | 2026-11-05 al 2026-11-11 | Kort (Backend e integración) | Implementar acceso a datos parametrizado | Proteger endpoints y separar permisos | Propuesta |
| 4 | 2026-11-05 al 2026-11-11 | Gael (Datos y MySQL) | Preparar SQL de esquema y FKs | Revisar índices y validación referencial | Propuesta |
| 4 | 2026-11-05 al 2026-11-11 | Fernando (Frontend e interfaz) | Definir vistas de servicios y garantías | Diseñar resumen administrativo | Propuesta |
| 4 | 2026-11-05 al 2026-11-11 | Aarón (Requisitos y calidad) | Revisar aceptación de servicios y garantías | Organizar artefactos Scrum y evidencias | Propuesta |
| 5 | 2026-11-12 al 2026-11-18 | Kort (Backend e integración) | Implementar flujo de citas transaccional | Preparar endpoints de clientes y motocicletas | Propuesta |
| 5 | 2026-11-12 al 2026-11-18 | Gael (Datos y MySQL) | Comprobar compatibilidad entre entidades y API | Revisar transacciones y control de aforo | Propuesta |
| 5 | 2026-11-12 al 2026-11-18 | Fernando (Frontend e interfaz) | Precisar contratos HTTP con backend | Diseñar guards por rol e interceptor JWT | Propuesta |
| 5 | 2026-11-12 al 2026-11-18 | Aarón (Requisitos y calidad) | Documentar riesgos de seguridad y SQL | Preparar plan de pruebas funcionales | Propuesta |
| 6 | 2026-11-19 al 2026-11-26 | Kort (Backend e integración) | Integrar módulos de servicios, garantías e indicadores | Compilar backend con GitHub Actions y corregir errores | Propuesta |
| 6 | 2026-11-19 al 2026-11-26 | Gael (Datos y MySQL) | Revisar consultas para reportes | Documentar pruebas pendientes de persistencia | Propuesta |
| 6 | 2026-11-19 al 2026-11-26 | Fernando (Frontend e interfaz) | Preparar integración Angular/Ionic con API | Verificar accesibilidad y compilación frontend | Propuesta |
| 6 | 2026-11-19 al 2026-11-26 | Aarón (Requisitos y calidad) | Revisar aceptación por módulo y responsables | Consolidar estado real de entregables | Propuesta |

## Referencia técnica del 26/11/2026

- Implementación publicada el 26/11/2026 en la rama `main`: solución .NET 10 por capas, contratos CQRS, acceso MySQL, endpoints REST y autenticación JWT.
- Build backend en GitHub Actions: exitoso para el commit `48c354390856cee97939b3c4412850db7fbbedb8`.
- La comprobación de esta etapa fue la compilación backend. La integración posterior y sus pruebas automatizadas se documentan en la [entrega V9.3](../documentacion/ENTREGA_FINAL.md).

## Seguimiento académico vigente

- [Seguimiento de cinco semanas y actividades Scrum](https://iokort.atlassian.net/browse/SCRUM-35).
- [Historias de usuario y estimaciones](https://iokort.atlassian.net/issues/?jql=project%20%3D%20SCRUM%20AND%20issuetype%20%3D%20Story).
- [Entrega final V9.3 y validación técnica](../documentacion/ENTREGA_FINAL.md).

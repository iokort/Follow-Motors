# Follow Motors — Entrega final V9.3

**Periodo de referencia:** 28 de octubre–1 de diciembre de 2026 (35 días). **Registro consolidado:** 1 de diciembre de 2026.

Aplicación web adaptable a móviles para administrar el seguimiento de servicios de motocicletas. Angular/Ionic con MVVM, API ASP.NET Core .NET 10, arquitectura por capas con CQRS, MediatR, validadores y repositorios MySQL. Sin instalables nativos en esta versión.

## Gestión del proyecto

- [Tablero Scrum](https://iokort.atlassian.net/jira/software/projects/SCRUM/boards/1)
- [Seguimiento documental y trazabilidad (SCRUM-35)](https://iokort.atlassian.net/browse/SCRUM-35)
- [Backlog del proyecto](https://iokort.atlassian.net/browse/SCRUM)
- [Aplicación web](https://iokort.com/followmtrs/login)

La cronología organiza el trabajo en cinco ventanas de una semana, no cinco sprints cerrados en Jira. Las agendas de las ceremonias se reconstruyen como planeación y los enlaces corresponden a evidencia verificable. No se modifican las fechas de los commits, de las incidencias o de los sprints.

| Semana | Periodo | Enfoque | Seguimiento en Jira | Registro de referencia |
|---|---|---|---|---|
| 1 | 28/10–03/11 | Alcance, requisitos y arquitectura | [SCRUM-36](https://iokort.atlassian.net/browse/SCRUM-36) | Documentos de planeación y stakeholders fechados el 30/10 (incluidos en la entrega). No hay commits en esta ventana. El primer commit del 04/11 registra reglas y arquitectura. [Fuente 1](https://github.com/iokort/Follow-Motors/commit/e98a0e3d8a76ee7163839f289b5d056895bb4a0e) |
| 2 | 04/11–10/11 | Base técnica y primeros módulos | [SCRUM-38](https://iokort.atlassian.net/browse/SCRUM-38) | 24 commits registrados el 04–05/11. PR #7, #39, #41, #42 y #47: infraestructura, esquema, frontend y documentación. [Fuente 1](https://github.com/iokort/Follow-Motors/pull/7), [Fuente 2](https://github.com/iokort/Follow-Motors/pull/39), [Fuente 3](https://github.com/iokort/Follow-Motors/pull/42), [Fuente 4](https://github.com/iokort/Follow-Motors/pull/47) |
| 3 | 11/11–17/11 | Refinamiento funcional y modelo de datos | [SCRUM-39](https://iokort.atlassian.net/browse/SCRUM-39) | 6 commits del 15/11; PR #54 y #55: cuatro épicas, doce historias de la documentación, 88 CRC y esquema MySQL/EER. [Fuente 1](https://github.com/iokort/Follow-Motors/pull/54), [Fuente 2](https://github.com/iokort/Follow-Motors/pull/55) |
| 4 | 18/11–24/11 | Interfaces, flujos y preparación de módulos | [SCRUM-40](https://iokort.atlassian.net/browse/SCRUM-40) | Documento académico Unidad III de diseño de interfaces conservado el 21/11, incluido en la entrega. No hay commits en esta ventana.  |
| 5 | 25/11–01/12 | Integración V9.3, pruebas y entrega | [SCRUM-37](https://iokort.atlassian.net/browse/SCRUM-37) | 42 commits al corte original del 01/12, 35 incidencias creadas 25–26/11, aportes #59/#60/#61, integración #58 y corrección #64; CI 172 aprobada. No acredita aceptación funcional completa de RF-01–RF-06. [Fuente 1](https://github.com/iokort/Follow-Motors/pull/59), [Fuente 2](https://github.com/iokort/Follow-Motors/pull/60), [Fuente 3](https://github.com/iokort/Follow-Motors/pull/61), [Fuente 4](https://github.com/iokort/Follow-Motors/pull/58), [Fuente 5](https://github.com/iokort/Follow-Motors/pull/64), [Fuente 6](https://github.com/iokort/Follow-Motors/actions/runs/46655479469) |

Las 15 agendas de Daily, las cinco distribuciones semanales de tareas, las revisiones de incremento y las acciones de mejora están disponibles en las subtareas enlazadas. Los análisis iniciales y la documentación de diseño se incluyen en el paquete académico.

## Estrategia de ramas y trazabilidad Git

| Rama/familia | Uso observado | Evidencia |
|---|---|---|
| main | Versión definitiva de la aplicación | [Commit de código validado 3c832570](https://github.com/iokort/Follow-Motors/commit/3c83257041ae7c2206a5a554cb2f7aec3c8678fa) |
| develop | Base inicial de integración | [PR #6](https://github.com/iokort/Follow-Motors/pull/6), [PR #7](https://github.com/iokort/Follow-Motors/pull/7) |
| feature/* | Trabajo por funcionalidad; ramas de base de datos, frontend y requisitos SCRUM | [PR #39](https://github.com/iokort/Follow-Motors/pull/39), [PR #42](https://github.com/iokort/Follow-Motors/pull/42), [ramas](https://github.com/iokort/Follow-Motors/branches) |
| integration/* | Integración de interfaz | [PR #41](https://github.com/iokort/Follow-Motors/pull/41), [PR #42](https://github.com/iokort/Follow-Motors/pull/42) |
| aporte/* | Aportes de V9.3 preservados | [PR #59](https://github.com/iokort/Follow-Motors/pull/59), [PR #60](https://github.com/iokort/Follow-Motors/pull/60), [PR #61](https://github.com/iokort/Follow-Motors/pull/61) |
| chore/*, ci/* | Integración y validación final | [PR #58](https://github.com/iokort/Follow-Motors/pull/58), [PR #64](https://github.com/iokort/Follow-Motors/pull/64) |
| respaldo/* | Respaldo del estado anterior a la integración | [Inventario de ramas](https://github.com/iokort/Follow-Motors/branches) |

Se utiliza una rama de cambios acotados, un Pull Request con descripción y trazabilidad, verificación automatizada cuando corresponde y fusión a main. No se afirma que develop esté sincronizada con V9.3 ni que todos los PR hayan recibido aprobaciones formales.

## Código y validación

- [Integración V9.3, PR #58](https://github.com/iokort/Follow-Motors/pull/58).
- [Corrección de validación y CI, PR #64](https://github.com/iokort/Follow-Motors/pull/64).
- [GitHub Actions, ejecución 172](https://github.com/iokort/Follow-Motors/actions/runs/46655479469), al código validado de 01/12: compilaciones .NET 10 y Angular/Ionic, pruebas de dominio/aplicación, 28 pruebas Node, verificación de arquitectura, instalación del esquema MySQL de 20 tablas, prueba transaccional y comprobación HTTP. La ejecución no reemplaza pruebas de aceptación completas de RF-01 a RF-06.
- [Historial de commits](https://github.com/iokort/Follow-Motors/commits/main/), [ramas](https://github.com/iokort/Follow-Motors/branches) y [Pull Requests](https://github.com/iokort/Follow-Motors/pulls?q=is%3Apr).
- [Esquema de instalación MySQL](../database/sql/INSTALAR_TODO.sql).

## Equipo y responsabilidades técnicas

- Kurt Cobain Vázquez Sánchez: Application/Domain, handlers, validadores, reglas y contratos; integración.
- Gael Lora Hernández: API, controllers, DTO, endpoints y Mediator.
- Aaron Trejo Hernández: Infrastructure, repositorios, transacciones, MySQL y coordinación de evidencia.
- Víctor Fernando Olivares Heredia: Angular/Ionic, MVVM, servicios, vistas y navegación.

Las historias, sus estimaciones y asignaciones se mantienen en Jira. Los documentos de planeación y stakeholders se entregan aparte; el diagrama EER se incorpora a los entregables técnicos.

## Alcance y cierre de V9.3 — 01/12/2026

- 40 incidencias SCRUM en Finalizado, incluidas 7 historias con 47 puntos estimados. Cierre del alcance académico: las incidencias limitadas o excluidas conservan su disposición expresa; no equivale a aceptación formal de todos los criterios. Sprint 0 se cerró el 01/12 en la fecha real; los otros sprints planificados no constituyen sprints ejecutados. Se preservan sus fechas originales. 
- Los tickets y PR históricos de GitHub se cerraron según su disposición. Integraciones supersedidas y actualizaciones de dependencias no adoptadas se cerraron sin fusionarlas; no se certifica su implementación. El código validado permanece intacto.
- Perfiles operativos: DIRECTOR (supervisión y reportes), GERENTE (clientes, motos, agenda, validaciones y estadísticas), MECANICO (trabajos, evidencia, entrega y estadísticas propias), CLIENTE (consulta de su expediente). ASESOR, VENDEDOR y CAJA existen en el catálogo de roles sin paneles operativos independientes en esta versión.
- RF-06: comunicación manual por WhatsApp mediante mensajes editables y apertura del enlace externo; no hay automatización de envíos ni recordatorios programados.
- [URL oficial de la aplicación](https://iokort.com/followmtrs/login): inicio de sesión público comprobado el 01/12. La pantalla informa que el gerente crea las cuentas de cliente al registrar una motocicleta. No se acreditan pruebas de sesión autenticada en producción ni aceptación formal.

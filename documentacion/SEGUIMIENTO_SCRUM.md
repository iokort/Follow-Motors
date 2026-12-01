# Follow Motors — Evidencias de seguimiento ágil (Scrum)

**Universidad Tecnológica de San Juan del Río** · DSM1SM-25ERS  
**Docente:** Othón Guzmán Docurro · **Versión:** V9.3  
**Periodo de referencia:** 28 de octubre–1 de diciembre de 2026 · **Registro consolidado:** 1 de diciembre de 2026.

[Seguimiento en Jira (SCRUM-35)](https://iokort.atlassian.net/browse/SCRUM-35) · [Entrega final V9.3](ENTREGA_FINAL.md)

## Daily Scrum

Agendas previstas del seguimiento semanal (21:00–21:15, hora de México).

### Semana 1 (28/10–03/11)

* 30/10 — Alinear alcance y requisitos; revisar reglas, perfiles, entidades y pantallas.
* 01/11 — Definir arquitectura por capas, contratos y flujo de datos.
* 03/11 — Preparar integración, convenciones de nombres y estructura inicial.

[Registro SCRUM-36](https://iokort.atlassian.net/browse/SCRUM-36)

### Semana 2 (04/11–10/11)

* 06/11 — Revisar infraestructura, esquema e interfaz integrados.
* 08/11 — Revisar separación de responsabilidades y consistencia de módulos.
* 10/11 — Preparar refinamiento de requisitos y dependencias de datos.

[Registro SCRUM-38](https://iokort.atlassian.net/browse/SCRUM-38)

### Semana 3 (11/11–17/11)

* 13/11 — Priorizar casos de uso y revisar relaciones y roles.
* 15/11 — Contrastar épicas, historias, CRC y modelo EER.
* 17/11 — Preparar validaciones, permisos e interfaces.

[Registro SCRUM-39](https://iokort.atlassian.net/browse/SCRUM-39)

### Semana 4 (18/11–24/11)

* 20/11 — Alinear componentes y servicios con formularios.
* 22/11 — Revisar navegación, permisos y consultas por perfil.
* 24/11 — Preparar integración de módulos y criterios de aceptación.

[Registro SCRUM-40](https://iokort.atlassian.net/browse/SCRUM-40)

### Semana 5 (25/11–01/12)

* 27/11 — Revisar backlog, capas y archivos pendientes de integración.
* 29/11 — Comparar aportes V9.3 y prevenir sobrescrituras.
* 01/12 — Comprobar integración, login, compilaciones, MySQL y cierre documental.

[Registro SCRUM-37](https://iokort.atlassian.net/browse/SCRUM-37)

## Sprint Planning

Objetivos y distribución prevista de actividades por periodo.

### Semana 1 (28/10–03/11)

Delimitar seguimiento de servicios, roles, requisitos, capas, entidades y navegación.

**Distribución prevista:** Kurt: alcance, casos de uso y contratos; Gael: recursos HTTP y roles; Aarón: modelo conceptual y persistencia; Víctor: navegación y pantallas.

[Registro SCRUM-36](https://iokort.atlassian.net/browse/SCRUM-36)

### Semana 2 (04/11–10/11)

Integrar infraestructura .NET, MySQL y frontend Angular/MVVM.

**Distribución prevista:** Kurt: Domain/Application y contratos; Gael: API, endpoints y configuración; Aarón: esquema MySQL V3 y repositorios; Víctor: Angular/MVVM y navegación.

[Registro SCRUM-38](https://iokort.atlassian.net/browse/SCRUM-38)

### Semana 3 (11/11–17/11)

Consolidar requisitos de expediente, agenda, mantenimiento y garantías y su correspondencia con MySQL.

**Distribución prevista:** Kurt: reglas y casos de uso; Gael: contratos y autorización API; Aarón: claves, restricciones y EER; Víctor: flujos de captura y consulta.

[Registro SCRUM-39](https://iokort.atlassian.net/browse/SCRUM-39)

### Semana 4 (18/11–24/11)

Alinear pantallas, servicios, DTO, validaciones y perfiles del sistema.

**Distribución prevista:** Kurt: handlers y validadores; Gael: contratos API–frontend; Aarón: repositorios y consultas; Víctor: vistas Ionic, ViewModels y experiencia de usuario.

[Registro SCRUM-40](https://iokort.atlassian.net/browse/SCRUM-40)

### Semana 5 (25/11–01/12)

Consolidar código final, backlog y evidencia técnica.

**Distribución prevista:** Kurt: Application/Domain y coordinación CI; Gael: controllers, DTO y API; Aarón: Infrastructure/MySQL; Víctor: frontend Angular/Ionic/MVVM.

[Registro SCRUM-37](https://iokort.atlassian.net/browse/SCRUM-37)

## Sprint Reviews

Revisión de incremento prevista y referencias documentales disponibles.

### Semana 1 (28/10–03/11)

**Tema de revisión:** 03/11: comprobar alcance, necesidades de interesados y arquitectura prevista.

**Evidencia:** Documentos de planeación y stakeholders del 30/10. Referencia de continuidad técnica: primer commit del 04/11, sobre reglas y arquitectura.

* https://github.com/iokort/Follow-Motors/commit/e98a0e3d8a76ee7163839f289b5d056895bb4a0e

[Registro SCRUM-36](https://iokort.atlassian.net/browse/SCRUM-36)

### Semana 2 (04/11–10/11)

**Tema de revisión:** 10/11: observar repositorio, esquema versionado y estructura frontend.

**Evidencia:** 24 commits registrados el 04–05/11. PR #7, #39, #41, #42 y #47: infraestructura, esquema, frontend y documentación.

* https://github.com/iokort/Follow-Motors/pull/7
* https://github.com/iokort/Follow-Motors/pull/39
* https://github.com/iokort/Follow-Motors/pull/42
* https://github.com/iokort/Follow-Motors/pull/47

[Registro SCRUM-38](https://iokort.atlassian.net/browse/SCRUM-38)

### Semana 3 (11/11–17/11)

**Tema de revisión:** 17/11: revisar requisitos refinados, reglas y modelo relacional.

**Evidencia:** 6 commits del 15/11; PR #54 y #55: cuatro épicas, doce historias de la documentación, 88 CRC y esquema MySQL/EER.

* https://github.com/iokort/Follow-Motors/pull/54
* https://github.com/iokort/Follow-Motors/pull/55

[Registro SCRUM-39](https://iokort.atlassian.net/browse/SCRUM-39)

### Semana 4 (18/11–24/11)

**Tema de revisión:** 24/11: contrastar navegación, estructura de vista y contratos de datos.

**Evidencia:** Documento académico de diseño de interfaces — Unidad III, del 21/11, incluido en la entrega.

[Registro SCRUM-40](https://iokort.atlassian.net/browse/SCRUM-40)

### Semana 5 (25/11–01/12)

**Tema de revisión:** 01/12: comprobar PR fusionados y CI 172; revisar cobertura funcional restante frente al Charter.

**Evidencia:** 42 commits al corte original del 01/12, 35 incidencias creadas 25–26/11, aportes #59/#60/#61, integración #58 y corrección #64; CI 172 aprobada. Alcance de verificación: integración y pruebas automatizadas.

* https://github.com/iokort/Follow-Motors/pull/59
* https://github.com/iokort/Follow-Motors/pull/60
* https://github.com/iokort/Follow-Motors/pull/61
* https://github.com/iokort/Follow-Motors/pull/58
* https://github.com/iokort/Follow-Motors/pull/64
* https://github.com/iokort/Follow-Motors/actions/runs/46655479469

[Registro SCRUM-37](https://iokort.atlassian.net/browse/SCRUM-37)

## Sprint Retrospective

Propuestas de mejora por periodo de seguimiento.

### Semana 1 (28/10–03/11)

Separar hipótesis de diseño de requisitos definitivos; mantener un registro común de decisiones.

[Registro SCRUM-36](https://iokort.atlassian.net/browse/SCRUM-36)

### Semana 2 (04/11–10/11)

Usar ramas revisables y comprobar los árboles antes de fusionar.

[Registro SCRUM-38](https://iokort.atlassian.net/browse/SCRUM-38)

### Semana 3 (11/11–17/11)

Mantener trazabilidad historia–regla–endpoint–tabla–prueba.

[Registro SCRUM-39](https://iokort.atlassian.net/browse/SCRUM-39)

### Semana 4 (18/11–24/11)

Acordar nombres de payload y rutas; verificar correspondencia con formularios.

[Registro SCRUM-40](https://iokort.atlassian.net/browse/SCRUM-40)

### Semana 5 (25/11–01/12)

Confirmar hashes/árbol, ejecutar CI en cada PR y vincular resultados con Jira; registrar revisiones reales.

[Registro SCRUM-37](https://iokort.atlassian.net/browse/SCRUM-37)

## User Stories

[Historias estimadas y asignadas en Jira](https://iokort.atlassian.net/issues/?jql=project%20%3D%20SCRUM%20AND%20issuetype%20%3D%20Story%20ORDER%20BY%20key%20ASC)

| Historia | Descripción | Responsable | Story Points | Estado |
|---|---|---|---:|---|
| [SCRUM-2](https://iokort.atlassian.net/browse/SCRUM-2) | Base técnica — integrar GitHub main con ZIP V9.3 Ionic/SOLID | Kurt Cobain Vázquez Sánchez | 5 | Finalizado |
| [SCRUM-5](https://iokort.atlassian.net/browse/SCRUM-5) | RF-01 — Autenticación y permisos | Kurt Cobain Vázquez Sánchez | 8 | Finalizado |
| [SCRUM-6](https://iokort.atlassian.net/browse/SCRUM-6) | RF-02 — Gestión de clientes y motocicletas | Gael Lora Hernández | 8 | Finalizado |
| [SCRUM-7](https://iokort.atlassian.net/browse/SCRUM-7) | RF-03 — Gestión de citas | Víctor Fernando Olivares Heredia | 8 | Finalizado |
| [SCRUM-8](https://iokort.atlassian.net/browse/SCRUM-8) | RF-04 — Garantías y mantenimiento | Kurt Cobain Vázquez Sánchez | 8 | Finalizado |
| [SCRUM-9](https://iokort.atlassian.net/browse/SCRUM-9) | RF-05 — Reportes administrativos | Víctor Fernando Olivares Heredia | 5 | Finalizado |
| [SCRUM-10](https://iokort.atlassian.net/browse/SCRUM-10) | RF-06 — Comunicación manual por WhatsApp (V9.3) | Kurt Cobain Vázquez Sánchez | 5 | Finalizado |

**Total: 7 historias · 47 puntos estimados.**

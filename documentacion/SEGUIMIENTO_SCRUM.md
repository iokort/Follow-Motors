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

Revisión documental del incremento: resultados, retroalimentación técnica y criterios de revisión por periodo.

### Semana 1 (28/10–03/11)

**Tema previsto (03/11):** contrastar el alcance, los interesados y la arquitectura planteada.

**Resultado documental:** la planificación integral V5 del 30/10 define el portal web y el seguimiento posventa, con 22 historias y 145 puntos preliminares. Establece la relación US → requisito → pantalla → endpoint → prueba. El análisis de stakeholders complementa las necesidades de dirección, gerencia, personal y clientes. El commit del 04/11 retoma reglas y arquitectura como continuidad técnica.

**Retroalimentación técnica del incremento:**

* El alcance inicial mezclaba navegación pública con portales privados. Conviene distinguir los módulos que realmente corresponden a la operación del taller de las funcionalidades exploratorias, para no aumentar el esfuerzo sin beneficio directo.
* Los permisos deben convertirse en criterios observables: el cliente consulta sus datos, el gerente administra los expedientes y el personal recibe únicamente las acciones de su perfil. La interfaz no sustituye la autorización de API.
* Los 145 puntos corresponden a una estimación inicial. Es necesario refinar el backlog al pasar de diseño a implementación, manteniendo la relación entre las historias originales y los requisitos definitivos.

**Criterio de revisión:** alcance priorizado, actores y límites definidos, y requisitos vinculados a casos de uso. Referencia de continuidad: SCRUM-1 y planificación del 30/10.

**Referencias:** Documentos de planeación y stakeholders del 30/10. Referencia de continuidad técnica: primer commit del 04/11, sobre reglas y arquitectura.

* https://github.com/iokort/Follow-Motors/commit/e98a0e3d8a76ee7163839f289b5d056895bb4a0e

[Registro SCRUM-36](https://iokort.atlassian.net/browse/SCRUM-36)

### Semana 2 (04/11–10/11)

**Tema previsto (10/11):** revisar infraestructura, esquema MySQL y estructura frontend.

**Resultado técnico documentado:** el PR #7 integró la base .NET 10, API de salud, MySQL de desarrollo, pruebas JS y CI; el PR #39 añadió el esquema MySQL V3 con claves, catálogos y servicios de 3, 6 y 12 meses. El PR #41 conservó los 68 archivos de la interfaz original y corrigió el carácter accidental anterior al DOCTYPE. El PR #42 añadió Angular 22, TypeScript y MVVM mediante un adaptador, sin sustituir la interfaz. El PR #47 organizó historias, épicas y CRC.

**Retroalimentación técnica del incremento:**

* La integración gradual protegió la contribución previa del frontend y el esquema de datos. Es importante revisar el diff de una rama antes de fusionarla, en especial cuando modifica carpetas compartidas.
* Para evitar confusión entre una pantalla de demostración y un módulo operativo, cada vista debe conectarse a su servicio y contrato HTTP. Angular y MVVM establecieron la base de organización para esa evolución.
* El esquema debe utilizar sus restricciones y relaciones de manera consistente con los casos de uso; catálogos y periodos de servicios requieren una única fuente de definición.

**Criterio de revisión:** estructura integrada, compilaciones de los proyectos y scripts versionados, sin sobrescrituras de otras capas.

**Referencias:** 24 commits registrados el 04–05/11. PR #7, #39, #41, #42 y #47: infraestructura, esquema, frontend y documentación.

* https://github.com/iokort/Follow-Motors/pull/7
* https://github.com/iokort/Follow-Motors/pull/39
* https://github.com/iokort/Follow-Motors/pull/42
* https://github.com/iokort/Follow-Motors/pull/47

[Registro SCRUM-38](https://iokort.atlassian.net/browse/SCRUM-38)

### Semana 3 (11/11–17/11)

**Tema previsto (17/11):** contrastar requisitos, reglas operativas y modelo relacional.

**Resultado técnico documentado:** el PR #54 organizó cuatro épicas, doce historias y 88 tarjetas CRC, con reglas de negocio y escenarios de aceptación. El PR #55 incorporó el esquema relacional de 20 tablas y 32 claves foráneas, scripts para el EER y el diagrama Mermaid. La estructura permite relacionar usuarios, expedientes, motocicletas, citas, servicios y garantías.

**Retroalimentación técnica del incremento:**

* La definición de reglas y CRC facilita asignar responsabilidades a clases, pero los artefactos deben mantenerse alineados con la versión que se entrega; una historia de alcance anterior no debe presentarse como una función disponible si fue sustituida.
* El expediente debe evitar duplicar la información de motocicletas y servicios. Las claves y restricciones del modelo deben impedir registros huérfanos; la aplicación debe validar condiciones y estados antes de persistir.
* Los casos negativos deben incluir duplicidad, permisos insuficientes, citas incompatibles y garantías con servicios pendientes. El modelo es una buena base para los casos de uso, pero comprobar la estructura no sustituye la comprobación del flujo completo.

**Criterio de revisión:** cada regla funcional tiene una entidad o relación pertinente y una condición de aceptación verificable.

**Referencias:** 6 commits del 15/11; PR #54 y #55: cuatro épicas, doce historias de la documentación, 88 CRC y esquema MySQL/EER.

* https://github.com/iokort/Follow-Motors/pull/54
* https://github.com/iokort/Follow-Motors/pull/55

[Registro SCRUM-39](https://iokort.atlassian.net/browse/SCRUM-39)

### Semana 4 (18/11–24/11)

**Tema previsto (24/11):** revisar navegación, diseño de interfaces y contratos de datos.

**Resultado documental:** el documento académico de Unidad III del 21/11 reúne perfiles, wireframes, mockups, modelos de navegación, criterios de usabilidad, responsividad, accesibilidad y mensajes de interacción. Distingue los escenarios de escritorio, tableta y teléfono y propone retroalimentación para confirmaciones, errores, advertencias y validaciones.

**Retroalimentación técnica del incremento:**

* Los flujos de recepción requieren formularios eficientes y búsqueda de expedientes; el portal del cliente debe priorizar la consulta de motocicletas, historial y garantías, evitando controles administrativos que no corresponden a su perfil.
* Los mensajes de estado deben indicar qué ocurrió y cómo continuar, no depender únicamente de color ni mostrar detalles internos de la API. Las validaciones del formulario deben coincidir con las del servidor.
* El diseño responsivo debe conservar el contenido útil y las acciones principales en tamaños reducidos. Conviene comprobar contraste, etiquetas, foco, desplazamiento y navegación con teclado como criterios de evaluación.

**Criterio de revisión:** navegación por perfil, formularios consistentes, mensajes claros y diseño adaptable, con casos de evaluación definidos.

**Referencias:** Documento académico de diseño de interfaces — Unidad III, del 21/11, incluido en la entrega.

[Registro SCRUM-40](https://iokort.atlassian.net/browse/SCRUM-40)

### Semana 5 (25/11–01/12)

**Tema previsto (01/12):** revisar integración V9.3, compilaciones, pruebas, requisitos y entrega técnica.

**Resultado técnico documentado:** el PR #58 integró los 311 archivos de V9.3 verificados por hash y conservó los aportes disponibles. Los PR #59, #60 y #61 registran contribuciones de frontend y datos. El PR #64 corrigió un defecto concreto: el validador de inicio de sesión rechazaba espacios exteriores del correo mientras el handler los recortaba. GitHub Actions, ejecución 172, aprobó compilaciones .NET 10 y Angular/Ionic, pruebas de dominio/aplicación, 28 pruebas Node, verificación de arquitectura, instalación MySQL y prueba transaccional y HTTP.

**Retroalimentación técnica del incremento:**

* La comparación de archivos y la CI permitieron identificar discrepancias y validar una corrección mínima sin rediseñar el proyecto. El caso del correo demuestra la importancia de que la normalización sea coherente con la validación.
* Los cuatro perfiles y los módulos de clientes, motos, agenda, taller, garantías y reportes están vinculados a los requisitos V9.3. El alcance de WhatsApp corresponde a mensajes editables y apertura manual del enlace.
* Separar compilación, pruebas automatizadas y demostración en producción mejora la claridad de las evidencias. La validación funcional debe utilizar datos y perfiles autorizados de cada módulo.

**Criterio de revisión:** versión integrada en main, CI aprobada, referencias de historias y entregables técnicos identificados; alcance de las pruebas documentado.

**Referencias:** 42 commits al corte original del 01/12, 35 incidencias creadas 25–26/11, aportes #59/#60/#61, integración #58 y corrección #64; CI 172 aprobada. Alcance de verificación: integración y pruebas automatizadas.

* https://github.com/iokort/Follow-Motors/pull/59
* https://github.com/iokort/Follow-Motors/pull/60
* https://github.com/iokort/Follow-Motors/pull/61
* https://github.com/iokort/Follow-Motors/pull/58
* https://github.com/iokort/Follow-Motors/pull/64
* https://github.com/iokort/Follow-Motors/actions/runs/46655479469

[Registro SCRUM-37](https://iokort.atlassian.net/browse/SCRUM-37)

## Sprint Retrospective

Análisis del proceso de trabajo: aciertos, oportunidades de mejora, acciones propuestas, responsables y criterios de seguimiento.

### Semana 1 (28/10–03/11)

**Qué funcionó:** disponer de una planeación integral y un análisis de interesados permitió definir el problema antes de construir pantallas; las historias preliminares ayudaron a identificar dependencias entre agenda, expedientes y servicios.

**Qué se puede mejorar:** el alcance inicial era amplio y la estimación todavía dependía de supuestos sobre operación, permisos y tecnología. Si cada integrante interpretaba una historia de manera distinta, podía implementar contratos incompatibles o funciones fuera del alcance.

**Acciones de mejora:**

* **Kurt y Aarón:** revisar los requisitos por prioridad, asociar cada historia con su criterio de aceptación y registrar las decisiones de alcance en Jira. Criterio: cada RF tiene una historia identificable y una referencia documental.
* **Gael y Víctor:** alinear rutas de API, acceso por perfil y navegación antes de implementar cada formulario. Criterio: las rutas y acciones de cada perfil se pueden representar en una matriz de permisos sin ambigüedad.
* **Equipo:** mantener una versión de referencia para los documentos y anotar los cambios en GitHub mediante PR. Criterio: el Charter, las historias y la versión técnica utilizan la misma nomenclatura.

**Aprendizaje:** priorizar un flujo pequeño y verificable de posventa es más útil que abarcar todas las ideas iniciales; la planificación debe evolucionar con el alcance.

[Registro SCRUM-36](https://iokort.atlassian.net/browse/SCRUM-36)

### Semana 2 (04/11–10/11)

**Qué funcionó:** los PR #39, #41 y #42 muestran una integración por incrementos: primero estructura de datos, después interfaz preservada y finalmente el entorno Angular. Esto facilita comparar las aportaciones y reduce el riesgo de perder archivos.

**Qué se puede mejorar:** había contribuciones en ramas distintas, con tecnologías y estructuras todavía en transición. Fusionar una rama con archivos desactualizados podía reintroducir código que ya se había sustituido. El adaptador inicial de Angular exigía distinguir la migración del comportamiento original.

**Acciones de mejora:**

* **Equipo:** actualizar cada rama desde la referencia acordada y revisar nombre, cantidad y contenido de los archivos modificados antes de abrir el PR. Criterio: un PR de frontend no reemplaza archivos de backend o database sin justificación.
* **Aarón:** conservar el SQL de instalación y verificación como artefactos versionados. Criterio: el esquema puede recrearse en una base de prueba y comprobar sus restricciones.
* **Gael, Kurt y Víctor:** acordar las rutas y modelos de datos que comparten API, casos de uso y vistas. Criterio: cada formulario usa un contrato explícito, y su servicio puede probarse por separado.

**Aprendizaje:** integrar por capas y verificar el diff aporta más seguridad que reemplazar carpetas completas al final del desarrollo.

[Registro SCRUM-38](https://iokort.atlassian.net/browse/SCRUM-38)

### Semana 3 (11/11–17/11)

**Qué funcionó:** dividir el problema en cuatro épicas y vincularlo con CRC y un modelo relacional hizo visibles las dependencias entre las capas. El EER redujo la ambigüedad de las relaciones antes de integrar consultas y comandos.

**Qué se puede mejorar:** la documentación funcional se refinó mientras avanzaba el modelo. Si se mantienen varias versiones sin identificar la referencia vigente, pueden surgir diferencias entre historias, nombres de entidades, claves y reglas implementadas.

**Acciones de mejora:**

* **Aarón y Kurt:** construir la trazabilidad historia → regla → entidad → caso de uso → prueba con los RF-01 a RF-06. Criterio: un requisito puede localizarse desde Jira hasta el código y el esquema.
* **Gael:** revisar que DTO y endpoints expresen las reglas sin exponer detalles de persistencia. Criterio: controllers delegan a casos de uso y no contienen SQL.
* **Víctor y Kurt:** incluir condiciones de validación y mensajes de error en el criterio de cada pantalla, no únicamente el camino exitoso. Criterio: el diseño contempla campos inválidos, accesos no autorizados y datos inexistentes.

**Aprendizaje:** documentar una regla una sola vez y trazarla a sus implementaciones disminuye contradicciones entre el análisis, la base de datos y las interfaces.

[Registro SCRUM-39](https://iokort.atlassian.net/browse/SCRUM-39)

### Semana 4 (18/11–24/11)

**Qué funcionó:** los prototipos permitieron anticipar la distribución de la información según el tipo de usuario; la guía de estilo y los ejemplos de mensajes ayudan a mantener una interacción consistente.

**Qué se puede mejorar:** diseñar una pantalla sin coordinar su DTO, los campos obligatorios y los permisos puede generar volver a trabajar en varias capas. La apariencia responsiva tampoco garantiza que las tareas sean fáciles de completar con datos reales.

**Acciones de mejora:**

* **Víctor y Gael:** contrastar cada pantalla con su servicio HTTP y estructura del DTO. Criterio: los nombres, tipos y requisitos de los campos coinciden en formulario y contrato.
* **Kurt:** definir la respuesta de validación y los errores de negocio; Víctor los presenta con instrucciones comprensibles. Criterio: una operación rechazada explica el dato o condición que se debe corregir.
* **Equipo:** utilizar una lista común de revisión de interfaz (resolución móvil y escritorio, foco, etiquetas, contraste, carga, error y estados vacíos). Criterio: las pruebas se registran por flujo y perfil.

**Aprendizaje:** la interfaz y los casos de uso deben avanzar como un mismo flujo de interacción. Revisar los contratos antes de desarrollar reduce ajustes tardíos y mejora la consistencia.

[Registro SCRUM-40](https://iokort.atlassian.net/browse/SCRUM-40)

### Semana 5 (25/11–01/12)

**Qué funcionó:** el control de integridad de archivos, los PR de integración y la CI permitieron recuperar la referencia V9.3 y localizar el defecto de validación del correo. Mantener el cambio acotado preservó la arquitectura y redujo el riesgo de regresiones.

**Qué se puede mejorar:** los aportes distribuidos en paquetes y ramas requieren una comprobación temprana de que cada integrante subió los archivos previstos. La evidencia de compilación y la prueba de una ruta HTTP no cubren por sí solas todos los casos de cada perfil. La vinculación de PR con historias debe formar parte del flujo desde el inicio.

**Acciones de mejora:**

* **Kurt y equipo:** validar el inventario de archivos y comparar los cambios antes de cada fusión; ejecutar la CI y revisar su resultado. Criterio: rama principal contiene los archivos acordados y las comprobaciones automatizadas están aprobadas.
* **Gael y Aarón:** comprobar la configuración de API y persistencia del entorno de demostración. Criterio: endpoints responden con el estado esperado y utilizan datos de prueba autorizados.
* **Víctor y Kurt:** revisar la interacción UI–API por perfil, incluyendo inicio/cierre de sesión, registro, agenda, validación del taller y consulta. Criterio: registrar resultado y evidencia por escenario, incluidos los negativos.
* **Aarón:** enlazar cada historia con el PR, resultado de prueba y documentación de cierre. Criterio: un evaluador puede navegar del backlog al incremento y a su evidencia sin depender de explicaciones adicionales.

**Aprendizaje:** la calidad mejora cuando integración, pruebas y documentación se realizan de manera continua; centralizar la revisión en los resultados verificables evita perder aportaciones y facilita explicar el código.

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

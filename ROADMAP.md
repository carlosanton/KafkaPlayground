# Plan del curso

Seguimiento formativo en español. Cada fila agrupa conceptos que se comprueban en el mismo experimento o decisión. El orden permite observar el problema antes de añadir su solución. Duraciones en minutos, incluida la revisión. Estados posibles: Pending, In Progress y Completed.

## 1. Fundamentos

| Lección | Objetivo | Requiere | Min | Estado |
|---|---|---|---|---|
| 1 | Decidir cuándo usar Kafka frente a RabbitMQ u otras alternativas | Commit inicial | 30 | Pending |
| 2 | Dibujar un clúster con brokers, topics, particiones, productores y consumidores | 1 | 30 | Pending |
| 3 | Relacionar grupos y offsets con la lectura independiente | 2 | 30 | Pending |
| 4 | Explicar replicación y coordinación con KRaft frente a ZooKeeper | 3 | 30 | Pending |

## 2. Instalación y configuración

| Lección | Objetivo | Requiere | Min | Estado |
|---|---|---|---|---|
| 5 | Levantar Kafka 4.x con KRaft y justificar cada parámetro de Compose | 4 | 60 | Pending |
| 6 | Validar listeners anunciados desde el host y los contenedores | 5 | 60 | Pending |
| 7 | Instalar la interfaz gráfica, crear topics e inspeccionar mensajes y particiones | 6 | 60 | Pending |
| 8 | Comprobar persistencia y retención tras reinicios | 7 | 60 | Pending |

## 3. Integración con .NET

| Lección | Objetivo | Requiere | Min | Estado |
|---|---|---|---|---|
| 9 | Configurar Confluent.Kafka, DI y appsettings en Orders | 8 | 60 | Pending |
| 10 | Serializar y publicar desde el primer productor | 9 | 60 | Pending |
| 11 | Deserializar y consumir desde un Worker | 10 | 60 | Pending |
| 12 | Separar casos de uso, handlers y puertos de los adaptadores y gestionar su ciclo de vida | 11 | 60 | Pending |

## 4. Grupos, particiones y escalabilidad

| Lección | Objetivo | Requiere | Min | Estado |
|---|---|---|---|---|
| 13 | Comparar dos GroupId con un grupo compartido en varias instancias | 12 | 60 | Pending |
| 14 | Variar la relación entre consumidores y particiones y medir lag | 13 | 60 | Pending |
| 15 | Observar distribución por clave y límites del orden | 14 | 60 | Pending |
| 16 | Provocar rebalances al añadir y retirar instancias y comparar estrategias | 15 | 60 | Pending |

## 5. Offsets y recuperación

| Lección | Objetivo | Requiere | Min | Estado |
|---|---|---|---|---|
| 17 | Distinguir posición, procesamiento y commits automáticos y manuales | 16 | 60 | Pending |
| 18 | Publicar durante una parada y fallar antes y después del commit | 17 | 60 | Pending |
| 19 | Reproducir datos con grupos nuevos y AutoOffsetReset | 18 | 60 | Pending |
| 20 | Comparar retención y compactación del log | 19 | 60 | Pending |

## 6. Fiabilidad y errores

| Lección | Objetivo | Requiere | Min | Estado |
|---|---|---|---|---|
| 21 | Delimitar at-most-once, at-least-once y exactly-once | 20 | 90 | Pending |
| 22 | Probar acknowledgements, reintentos e idempotencia del productor | 21 | 90 | Pending |
| 23 | Aislar fallos transitorios y permanentes con retry topics y DLT | 22 | 90 | Pending |
| 24 | Detectar duplicados y diseñar consumo idempotente | 23 | 90 | Pending |
| 25 | Probar apagado controlado, recuperación y backpressure | 24 | 90 | Pending |

## 7. Arquitectura distribuida

| Lección | Objetivo | Requiere | Min | Estado |
|---|---|---|---|---|
| 26 | Distinguir comandos, eventos de dominio y de integración | 25 | 90 | Pending |
| 27 | Evolucionar contratos y verificar compatibilidad con Schema Registry | 26 | 90 | Pending |
| 28 | Introducir persistencia con EF Core y demostrar inconsistencia en escrituras dobles | 27 | 90 | Pending |
| 29 | Aplicar Outbox y comparar con transacciones distribuidas | 28 | 90 | Pending |
| 30 | Implementar Inbox y verificar idempotencia persistente | 29 | 90 | Pending |
| 31 | Evaluar sagas, coreografía y orquestación entre servicios autónomos | 30 | 90 | Pending |
| 32 | Configurar autenticación y seguridad del clúster | 31 | 90 | Pending |
| 33 | Simular pérdida de brokers y evaluar requisitos de producción | 32 | 90 | Pending |

## 8. Testing, observabilidad y portfolio

| Lección | Objetivo | Requiere | Min | Estado |
|---|---|---|---|---|
| 34 | Probar casos de uso, productores y consumidores de forma aislada | 33 | 90 | Pending |
| 35 | Usar Testcontainers para probar recuperación, duplicados y varios consumidores | 34 | 90 | Pending |
| 36 | Correlacionar logs estructurados, métricas y trazas con OpenTelemetry | 35 | 90 | Pending |
| 37 | Dockerizar aplicaciones y ejecutar el sistema con Compose | 36 | 90 | Pending |
| 38 | Automatizar compilación y pruebas en GitHub Actions | 37 | 90 | Pending |
| 39 | Reproducir experimentos y revisar README, diagramas y ADR para el portfolio | 38 | 90 | Pending |


# Service boundaries

The same project graph applies independently to Orders, Inventory and Notifications. Arrows represent direct project references.

```mermaid
flowchart LR
    Host[API or Worker] --> Application
    Host --> Infrastructure
    Infrastructure --> Application
    Application --> Domain
    Tests --> Application
    Tests --> Domain
```

The host owns configuration, logging and dependency registration. Application owns local DTOs. Domain contains immutable record models with no external dependencies. OrderLine has value equality. Product and order IDs are local references by value across service boundaries.

Infrastructure has no source files yet. Add adapters when a use case needs them. No service references another service's assemblies.


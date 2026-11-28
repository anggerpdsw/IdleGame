# Technical Decisions

Record durable repository decisions with context, choice, rejected alternatives, consequences, and affected systems.

Initial established decisions:

- Runtime and JSON take precedence over stale historical notes.
- UI does not own gameplay domain logic.
- Stable `ItemId` and `InstanceId` remain separate.
- Existing services, registries, handlers, pools, and serializers are reused before adding architecture.
- Save compatibility is preserved; structural save changes require a version and migration path.


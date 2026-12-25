# Changelog

All notable changes to this project will be documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.0.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [1.2.1] - 2026-12-25
### Fixed
- Singletons now work with Domain Reload disabled, the default in recent Unity versions:
  - `TSingletonBehaviour`, `TSceneSingletonBehaviour` (and therefore `PoolManager`) no longer return
    `null` from `Instance` on the second and later plays. The quit flag is now reset on every play.
  - `TSingleton` creates a new instance on every play instead of keeping data from the previous one.

### Changed
- Quit state is tracked by the internal `ApplicationState` class. `OnApplicationQuit` in the singleton
  base classes no longer does anything and is kept only so existing overrides still compile.
- Removed an unused `UnityEditor` import from the runtime script `MathUtils`.

## [1.2.0] - 2026-12-10
### Added
- **Event System** (`UtilSNR.Event`):
  - Type-safe, struct-based event bus: `Events.Subscribe<T>`, `Events.Unsubscribe<T>`, `Events.Publish<T>`.
  - Events are `struct`s implementing the `IDomainEvent` marker interface.
  - `DomainEventHub` can be instantiated for a local (non-global) event bus.
  - Subscriptions are cleared on entering Play Mode, so it is safe with Domain Reload disabled.
  - Editor-only assert against subscribing anonymous delegates (they cannot be unsubscribed).
  - In the Editor and debug builds, an exception in one listener is logged without
    stopping the remaining listeners.

## [1.1.2] - 2026-10-22
### Fixed
- Moved `ShowIfAttribute` to the runtime assembly so runtime components can use it
  without referencing editor-only assemblies.
- Separated `ShowIfDrawer` into an Editor-only file while preserving the attribute's GUID.

### Changed
- Changed the attribute namespace from `UtilSNR.Editor.Utils` to `UtilSNR.Attributes`.
  Consumers using `ShowIf` must update their imports; no `UNITY_EDITOR` guard is needed.

## [1.1.1] - 2026-07-11
### Fixed
- Separated single root `UtilSNR.asmdef` into two assembly definitions:
  - `Runtime/UtilSNR.Runtime.asmdef` for runtime scripts.
  - `Editor/UtilSNR.Editor.asmdef` with `includePlatforms: ["Editor"]` for editor scripts.
- Resolved `CS0103` compile errors (`EditorGUILayout`, `EditorGUI` not found) caused by
  editor-only types being stripped when compiled under a platform-unrestricted assembly.

## [1.1.0] - 2026-06-12
### Added
- **Runtime Utilities:**
  - Object Pooling system: `IPoolable`, `PooledObject`, `PoolManager`.
  - Math utilities: `MathUtils`.
  - Common patterns: `TSingleton`, `TSingletonBehaviour`, `TSceneSingletonBehaviour`.
  - Extensions: `CancellationTokenSourceExtensions`.
- **Editor Utilities:**
  - `ScriptTemplatePreprocessor` for Unity script templates.
  - `EditorHelper` and `GizmoHelper`.
  - `ShowIfAttribute` for conditional inspector display.

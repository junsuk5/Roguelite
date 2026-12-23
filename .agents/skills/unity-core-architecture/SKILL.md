---
name: unity-core-architecture
description: >-
  Scaffolds and enforces a lightweight Unity core architecture with MVC layering
  (Common, Model, View, Controller), a zero-allocation struct-based GameEventBus,
  generic ComponentPool<T> object pooling, and EditMode tests. Use when setting up
  core infrastructure in a Unity project, adding gameplay events or pooled objects,
  or refactoring MonoBehaviours into testable MVC layers.
---

# Unity Core Architecture

Apply this lightweight architecture whenever scaffolding core gameplay infrastructure or refactoring features into decoupled, testable modules.

## Layering & Folder Structure

Organize feature code under four folders (matching `<Project>.<Feature>.<Layer>` namespaces):

- `Common/`: Genre-agnostic infrastructure with zero gameplay dependencies (`EventSystem`, `Pooling`).
- `Model/`: Pure C# data, formulas, configs, and `readonly struct : IGameEvent` definitions. No `UnityEngine.MonoBehaviour` or scene references.
- `View/`: Visuals, HUD, animations, VFX, and audio presentation. Subscribes to events or receives state; contains no core game rules.
- `Controller/`: `MonoBehaviour` orchestration, input handling, lifecycle (`OnEnable`/`OnDisable`), and bridging `Model` with `View`.

## Core Patterns

1. **Decoupled Communication (`GameEventBus`)**
   - Define events as `public readonly struct <Name>Event : IGameEvent`.
   - Use `GameEventBus.Publish(new ...)` from Controllers/Views and subscribe/unsubscribe symmetrically in `OnEnable` / `OnDisable`.
   - Never hold direct cross-system references just to notify UI, camera shake, hitstop, or score/progression updates.
   - Reserve `GameEventBus` for medium-frequency gameplay/UI/FX events, not per-frame tight physics loops.

2. **Object Pooling (`ComponentPool<T>`)**
   - Wrap `UnityEngine.Pool.ObjectPool<T>` with `ComponentPool<T>` and `IPoolable` (`OnSpawned`, `OnDespawned`).
   - Register pools with `PoolRegistry` so scene transitions or resets can clear all pools cleanly.
   - Guard `Release(item)` against null or already-inactive GameObjects.

3. **Reference Templates**
   - Read [patterns.md](./references/patterns.md) before writing `GameEventBus`, `ComponentPool<T>`, or `GameEventBusTests` from scratch.

## Workflow

1. Check if `Common/EventSystem` and `Common/Pooling` already exist in the project; reuse them if present.
2. Add pure C# state/formulas and `IGameEvent` structs under `Model/` first.
3. Add or update `Controller/` and `View/` scripts, keeping `Subscribe` in `OnEnable` and `Unsubscribe` in `OnDisable`.
4. Add EditMode unit tests for `Model/` logic and `GameEventBus` contracts (calling `GameEventBus.ClearAll()` in `[SetUp]` and `[TearDown]`).

## Verification

- Run EditMode tests (e.g., `unity test --test-mode editmode`) and confirm zero compile or console errors (`unity logs --console --level error`).

# State Machine by Code First Studio

A lightweight, extensible State Machine package for Unity that is designed to integrate with a variety of game types and architectures. It provides a ScriptableObject-driven workflow for defining states, actions and conditional transitions, plus a dedicated Transition Table editor and runtime debugging helpers to make authoring and debugging state logic fast and safe.

---

## 🚀 Features

- **ScriptableObject-first** workflow: create reusable `State`, `StateActionSO`, and `StateConditionSO` assets. 🔁
- **Transition Table** asset for authoring state graphs in data (no scene-only wiring). 🗺️
- **Editor Tools**: a `State Machine Editor` window to browse and edit `TransitionTableSO` assets. 🛠️
- **Runtime Debugging**: editor-only debugger helps inspect transitions and condition evaluations during play. 🐞
- **Component-friendly**: `StateMachineController` MonoBehaviour can Get/Add components safely and cache them for performance. ⚡
- **Template scripts** for quickly creating new Action/Condition ScriptableObject classes. ✨

---

## 📦 Installation

Two easy ways to add the package to your project:

1. **From disk (local package)**
   - In Unity: Window → Package Manager → Add package from disk… → select this package's `package.json`.
2. **From Git** (if you publish a repo)
   - Use a Git URL in Package Manager: `git+https://github.com/<org>/StateMachine.git?path=/`

Supported Unity versions: check the package `package.json` for the declared Unity compatibility.

---

## 🧭 Quick Start

1. Create a `Transition Table` asset: Assets → Create → State Machines → Transition Table.
2. Create `State` assets: Assets → Create → State Machines → State.
3. Create `StateActionSO` and `StateConditionSO` assets using the helper templates: Assets → Create → State Machines → Action Script / Condition Script.
4. Author transitions in the `TransitionTableSO`, selecting `From` and `To` states and adding `Conditions` with `And/Or` operators.
5. Add the `StateMachineController` MonoBehaviour to a GameObject and assign the `TransitionTableSO` to the component.
6. Enter Play Mode — the machine will initialize the first state and evaluate transitions each frame.

---

## 🔧 Editor Tools

- Open the **State Machine Editor** window: CodeFirst → State Machine Editor. Use it to quickly browse and edit `TransitionTableSO` assets.
- Templates are available via Assets → Create → State Machines → **Action Script** / **Condition Script** and are prefilled to make creating new ScriptableObject types fast.

---

## 📘 Example Usage

Create a runtime action by adding a ScriptableObject type and a runtime class:

```csharp
using CFS.StateMachine;
using CFS.StateMachine.ScriptableObjects;

// MyMoveActionSO.cs (created with the Action Script template)
public class MyMoveActionSO : StateActionSO<MyMoveAction> { }

// MyMoveAction.cs
public class MyMoveAction : StateAction
{
    public override void Awake(StateMachineController stateMachine)
    {
        // cache components from the stateMachine, e.g. Rigidbody
        // stateMachine.TryGetComponent<Rigidbody>(out _rigidbody);
    }

    public override void OnUpdate()
    {
        // perform per-frame logic
    }
}
```

Create a condition similarly with the Condition Script template and implement the `Statement()` boolean logic.

Use `TransitionTableSO` to wire states and conditions. Conditions are grouped using `And`/`Or` and are evaluated with short-circuit logic for efficiency.

---

## 🧩 API Overview

Key types to know:

- `CFS.StateMachine.StateMachineController` — MonoBehaviour. Attach this to a GameObject and assign a `TransitionTableSO`.
- `CFS.StateMachine.ScriptableObjects.TransitionTableSO` — author transitions between `StateSO` assets.
- `CFS.StateMachine.ScriptableObjects.StateSO` — asset representing a state; contains `StateActionSO` references.
- `CFS.StateMachine.StateAction` / `StateActionSO` — runtime action and its asset wrapper.
- `CFS.StateMachine.Condition` / `StateConditionSO` — runtime conditional and its asset wrapper.

For full details, check the classes under `Runtime/Core` and `Runtime/ScriptableObjects`.

If upgrading from a version with `CFS.StateMachine.StateMachine`, rename references and `Awake` override parameters to `StateMachineController`. Check existing scenes and prefabs for missing components and reattach the component and transition table if needed.

---

## ✅ Debugging

- The package contains an editor-only `StateMachineDebugger` that logs transition evaluation and condition results to help track down unexpected state changes.
- The debugger is only active in the editor to avoid runtime overhead in builds.

---

## 📁 Samples & Tests

- The `Samples~` folder contains example templates to help bootstrap new actions and conditions.
- Unit tests (if present) live in the `Tests` folder — run them as part of your CI or with Unity Test Runner.

---

## 🤝 Contributing

Contributions are welcome! Please:

1. Fork the repository and open a pull request.
2. Follow the existing coding style and add tests for new features or bug fixes.
3. Update this README and any samples when adding new APIs or editor features.

---

## 📄 License

This project is licensed under the terms in `LICENSE` at the project root.

---

> 💡 Need help or want to report an issue? Open an issue in the repository with a clear reproduction case.

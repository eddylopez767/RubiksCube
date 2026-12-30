# 3×3 Cube Trainer

Greenfield Unity **6000.6.7f1** project (URP, Input System, UI Toolkit).

## Assemblies

- `RubiksCube.Core` — domain logic (no `UnityEngine`)
- `RubiksCube.Core.Tests` — EditMode + `dotnet/RubiksCube.Core.Tests.DotNet`
- `RubiksCube.Data` — DTOs and ScriptableObjects
- `RubiksCube.Runtime` — presenter, modes, persistence, URL gate
- `RubiksCube.UI` — UI Toolkit shell
- `RubiksCube.Editor` — JSON importer and catalog validation

## CI merge gates

```bash
bash Scripts/ci/run-core-tests.sh
bash Scripts/ci/check-release-gates.sh
```

## Catalog import

In Unity Editor: **RubiksCube → Import Algorithm Catalog**
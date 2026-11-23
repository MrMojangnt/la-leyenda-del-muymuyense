# Copilot instructions for this Unity project

## Project shape
- This is an early-stage 2D Unity game project using Unity `6000.6.10f1` (see `ProjectSettings/ProjectVersion.txt`) and .NET Standard 2.1 C#.
- Production-oriented scripts live under `Assets/Scripts/`; package/sample scripts under `Assets/TextMesh Pro/` are vendor examples and should not be treated as game code.
- Main areas are `Assets/Scenes/`, `Assets/Sprites/`, `Assets/Tiles/`, `Assets/Prefabs/`, and `Assets/Scripts/Movimiento_Personaje/` plus `Assets/Scripts/Dialog_System/`.
- `Assets/Scenes/para_Testar.unity` is a large tiled test/world scene; `Character_Move.unity` contains the character movement prototype; `SampleScene.unity` is the template scene.
- `Assets/practica.unity` is also a root-level experiment and is not the currently enabled build scene.

## Runtime/build workflow
- Open and run the project with Unity Hub using editor `6000.6.10f1`; regenerate `.csproj`/`.sln` files from Unity if package or script changes leave IDE project files stale.
- Use Unity Play Mode for behavior changes. The enabled build scene is `Assets/Scenes/SampleScene.unity` in `ProjectSettings/EditorBuildSettings.asset`, but movement/dialog prototypes should be tested in their own scenes.
- Build for macOS through Unity's **File > Build Profiles/Build Settings**. Do not hand-edit generated `Library/`, `Temp/`, `.csproj`, `.sln`, or `.slnx` files; those are regenerated or ignored.
- The Unity Test Framework package is installed, but no project test files are currently present. Validation therefore means Play Mode plus Unity compilation, not an existing CLI test suite.

## Script and scene conventions
- Game classes are MonoBehaviours with their scene/component bindings stored in `.unity` files. Match serialized fields and component IDs when renaming or moving scripts.
- New scripts generally go in the appropriate feature folder under `Assets/Scripts/` and use a descriptive public class name, unlike the current lowercase `movement` and `movement_player` names.
- Keep Rigidbody2D work in `FixedUpdate` and input sampling in `Update`. The current input-system prototype in `movement_zzz.cs` caches `InputSystem.actions.FindAction("Move")`, while `Movimiento.cs` uses the legacy `Input.GetKey` API.
- Cache `Rigidbody2D` and other components in `Start`/`Awake`; avoid repeated `GetComponent<>()` calls inside `Update`/`FixedUpdate`.
- Preserve `.meta` files and the Unity asset GUID system. Rename/move assets in the Unity Editor or update YAML references deliberately.

## Current implementation state (important)
- `Assets/Scripts/Movimiento_Personaje/Movimiento.cs` is attached to the `idle` character in `Character_Move.unity` and uses left/right arrow forces plus an inspector `moveSpeed` field in the scene even though that script does not currently read `moveSpeed`.
- `movement_zzz.cs` is a newer Input System implementation but is not visibly attached to an object in the inspected scenes. Do not assume it replaces `Movimiento.cs`.
- `DialogController.cs` is currently a scaffold: it has no dialog fields or behavior and contains an unnecessary `Unity.Collections.Tests.CoreCLR.TestJobs` import. Remove that import if touching or compiling the dialog system.
- Scene and script source can drift here: inspect both the `.cs` file and its `.unity` serialized component block before changing class names, public fields, or adding/removing components.

## Key integrations and assets
- URP 2D is configured (`com.unity.render-pipelines.universal`) and the camera components use `UniversalAdditionalCameraData`.
- Input System 1.x is installed and also exposed through `InputSystem.actions`; legacy input remains in `Movimiento.cs`, so choose one style for a feature and document its action binding.
- Aseprite 2D assets live in `Assets/Sprites/Hana Caraka - Base Character [sample]/`; use the imported Unity sprite assets rather than editing generated folders or `.meta` files manually.
- Tilemaps are used in `para_Testar.unity`; inspect Tilemap/TilemapRenderer/TilemapCollider components and the scene YAML together with assets under `Assets/Tiles/`.

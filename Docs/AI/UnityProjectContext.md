# Unity Project Context

<!-- unity-onboarding:generated:start -->
Analyzed: 2026-08-18
Project root: `C:/Users/gpope/Desktop/Everett/Limbo-Inspired`

## Summary

This is a newly initialized atmospheric 2D platformer project. Before the first gameplay pass it contained the Unity 2D URP template, one build scene, and no first-party scripts, prefabs, animation controllers, assemblies, or tests. The project now has a procedural first vertical-slice runtime under `Assets/Scripts/` plus project-level visual direction documents.

## Confirmed environment

- Unity: `6000.5.8f1` (`5cb7df797b7d`)
- Render pipeline: Universal Render Pipeline 2D package `17.6.0`; 2D template scene includes `Global Light 2D`.
- Input: Unity Input System package `1.20.0`; `ProjectSettings/ProjectSettings.asset` has `activeInputHandler: 1`.
- Build startup: `Assets/Scenes/SampleScene.unity` is the only enabled build scene.
- Camera: orthographic template camera, currently configured at size 5 before runtime slice setup.

## Important packages

2D Animation `15.1.0`, Aseprite `5.0.3`, PSD Importer `14.0.3`, SpriteShape `15.0.3`, Tilemap `1.0.0`, Tilemap Extras `8.0.3`, Input System `1.20.0`, Timeline `1.8.12`, UGUI `2.5.0`, and Unity Test Framework `1.7.0`.

## Current structure

- `Assets/Scenes/`: `SampleScene.unity` and the URP 2D template scene.
- `Assets/Settings/`: URP assets and scene template settings.
- `Assets/Scripts/`: procedural bootstrap, player controller, camera, hazards, and atmospheric drift.
- Root docs: `VISUAL_REFERENCE.md`, `ART_DIRECTION.md`, and `ANIMATION_GUIDELINES.md`.
- No `.asmdef` or `.asmref` files are currently present.

## Architecture

Confirmed: small MonoBehaviour-based runtime composition. A `RuntimeInitializeOnLoadMethod` installs an `AtmosphericWorldBuilder`, which creates original procedural sprite geometry, camera behavior, atmosphere, hazards, and the player at runtime. Player movement is isolated in `PlayerController2D`; camera follow is isolated in `AtmosphericCamera`; simple environmental motion is isolated in `AtmosphericDrift`.

## Testing and tooling

The Test Framework package is installed, but no first-party tests or test assemblies exist yet. No Unity MCP tools were available in the current Codex tool surface; validation is therefore based on repository evidence and Unity batch/editor checks when the editor executable is available.

## Constraints and risks

- Procedural visuals are intentionally a first-slice foundation, not final authored art.
- The scene remains mostly template-authored; runtime composition is currently the source of the playable slice.
- Final polish still requires actual Unity play-mode inspection, tuning, authored animation assets where justified, audio, and performance validation.
<!-- unity-onboarding:generated:end -->

# Tower Pop

[Türkçe](README.tr.md)

A portfolio playable: 3D match-3 on a cylindrical tower rising out of a toy chest.
Match blocks along a ring or a column, push the tower back into the chest, and
keep the robot away from the ceiling lamp for 45 seconds.

- Design: `docs/superpowers/specs/2026-09-13-tower-pop-design.md`
- Implementation plan: `docs/superpowers/plans/2026-09-13-tower-pop.md`
- Playworks findings and measurements: `docs/playworks-spike.md`

## Requirements

Unity **6000.0.83f1** (Playworks 7.2.0 supports up to 6000.0), Unity CLI
(`unity`), Playworks SDK `../stackrunner-unity/playworks/7.2.0` (linked in the
manifest via a `file:` path).

## Commands

All from this folder, **with the Editor closed**:

| Task | Command |
|---|---|
| Project settings | `unity run TowerPop -- -executeMethod TowerPop.EditorTools.TpSetup.Configure -logFile TowerPop/Logs/setup.log` |
| Symbol atlas + Block.mat | `unity run TowerPop -- -executeMethod TowerPop.EditorTools.TpArt.Generate -logFile TowerPop/Logs/art.log` |
| Main scene | `unity run TowerPop -- -executeMethod TowerPop.EditorTools.TpScene.Create -logFile TowerPop/Logs/scene.log` |
| Tests | `unity test TowerPop --mode EditMode --output TowerPop/Logs/tests.xml` |
| Smoke test | `unity run TowerPop -- -executeMethod TowerPop.EditorTools.TpSmoke.Run -logFile TowerPop/Logs/smoke.log` |
| Composition capture | `unity run TowerPop -- -executeMethod TowerPop.EditorTools.TpCapture.CaptureWorld -logFile TowerPop/Logs/capture.log` |
| Export mode without asmdefs | `powershell -File tools/export-mode.ps1 on` / `off` |

## Architecture

| Layer | Where | Notes |
|---|---|---|
| Game logic | `Assets/TowerPop/Logic` | Unity-free C#: `Board` (8×14 grid, row 0 at the top, **fills from the bottom**), `Feeder`, `Rise`, `AdRules`, `AdFlow`, `TutorialBoard` |
| View | `Runtime/Tower` | `TowerView` plays back the logic's event list in phases and never reads the board |
| Input | `Runtime/Tower/TowerInput` | a drag that starts on a block = swap, outside the tower = rotate |
| World and rigs | `Runtime/Art` | procedural placeholders, `ModelSlot` |
| Effects | `Runtime/Fx` | no ParticleSystem: mesh pool |
| HUD | `Runtime/UI` | uGUI, sprites generated at runtime |
| Session | `Runtime/Game/GameRoot` | single time source, ad flow, Playworks calls |

The scene only contains `GameRoot`; everything else is built from code at runtime.

## Replacing a placeholder model with a real one

Every model sits under the `content` child of a `ModelSlot` root. Put the real
model under `content` and delete the old one; **as long as the node names below
are kept, the game code does not change**:

| Slot | Origin | Required nodes |
|---|---|---|
| `robot` | sole of the feet, facing −Z, height ≈ 0.83 m | `body`, `head`, `visor`, `eye_l`, `eye_r`, `antenna`, `arm_l`, `arm_r` (shoulder pivot), `foot_l`, `foot_r` |
| `chest` | floor centre, inner half-width ≥ 1.4 m, opening at y = 1.0 | `lid` (rear hinge pivot; open at x = 110°) |
| `lamp` | ceiling mount, bottom of the bulb at y = 7.35 | `shade` (swing pivot), `bulb` |
| `shelf`, `bed`, `teddy`, `toy_car`, `block_stack`, `window` | floor/wall | — |

The wedge blocks (`WedgeMesh`) are not replaced: the exact 45° and the radius are part of the game logic.

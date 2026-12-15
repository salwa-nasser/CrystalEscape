# Requirements Checklist

Source: the instructor's project document (main reference) and our submitted proposal.
"Where" = where to find it in the project. Status: **Implemented** means the code/configuration exists; the in-game behaviour must still be confirmed with `TEST_CHECKLIST.md` (the code could not be run in the environment where it was written).

## A. Instructor - Functional requirements

| # | Requirement | How it is implemented | Where |
|---|---|---|---|
| A1 | 3D environment (indoor/outdoor) | Walled 40 x 40 arena with floor, 4 walls, 5 platforms, 6 obstacles, pillars, floating shards | `CrystalEscapeBuilder.BuildEnvironment()` -> GameScene > Environment |
| A2 | Geometric objects / primitives | Everything is built from Cube, Sphere, Cylinder, Capsule primitives (player, crystals, portal too) | Builder; Prefabs `Player`, `Crystal`, `Portal` |
| B1 | Dynamic camera (first/third/orbit) | Third-person orbit camera that follows the player | `CameraController.cs` on Main Camera |
| B2 | Camera moves with user input | Mouse X/Y rotate the camera (pitch limited -10..55 deg) | `CameraController.LateUpdate()`, `GameInput.Look` |
| C1 | At least one light source | Directional light "moonlight" (soft shadows) + point lights on crystals and portal | GameScene > Lights; `Crystal` and `Portal` prefabs |
| C2 | Diffuse / specular / Phong / Gouraud | Unity Lit shader: diffuse from lights, specular highlights from Smoothness/Metallic (crystals 0.95, obstacles 0.75) | Materials in `Assets/Materials` |
| D1 | 2+ textured objects OR different shading materials | **Both**: Floor and Walls use generated textures (`FloorTiles.png`, `WallBricks.png`, tiled); 15 materials with different colour/metallic/smoothness/emission | `Assets/Textures`, `Assets/Materials`, `MakeMaterial()` |
| E1 | 3+ user input types | Keyboard movement (WASD/arrows), mouse look, jump (Space), collect events, portal interaction, pause (Esc), mouse clicks on UI buttons | `GameInput.cs`, `PlayerController`, UI scripts |
| F1 | At least one animated element | Crystals spin, bob and pulse; portal ring spins, disc/light pulse; pillar orbs and shards animate; player bobs/squashes | `SimpleAnimation.cs`, `PortalController.Update()`, `PlayerController.AnimateBody()` |
| G1 | Simple objective | Collect 5 crystals, unlock portal, reach it | `CrystalManager`, `PortalController`, `GameManager` |

## B. Instructor - Technical requirements

| # | Requirement | Implementation | Where |
|---|---|---|---|
| T1 | Model/View/Projection | Model: each object's Transform. View: camera position/rotation computed each frame. Projection: perspective, FOV 60 | `CameraController.ConfigureProjection()` and `LateUpdate()` |
| T2 | Translate / scale / rotate | Translate: `CharacterController.Move`, crystal bobbing. Rotate: `transform.Rotate`, player turning. Scale: crystal/portal pulse, player squash, scaled primitives | `PlayerController`, `SimpleAnimation`, `PortalController` |
| T3 | Camera controls | Orbit with mouse, wall collision (SphereCast), pitch limits | `CameraController` |
| T4 | Real-time rendering ~30-60 FPS | Lightweight scene: about 60 primitives, 6 point lights, 1 shadowed directional light, no custom shaders | Whole project (measure with Stats panel) |
| T5 | Working render pipeline | Unity's own pipeline (URP or built-in); materials pick the correct Lit shader automatically | `FindLitShader()` |
| T6 | Code quality | Organized folders, one script per system, comments on graphics code, null checks | `Assets/Scripts` |
| T7 | Git commits by all members | See `COMMIT_PLAN.md` | GitHub |

## C. Instructor - Deliverables

| Deliverable | Where |
|---|---|
| Project proposal | Already submitted; game follows it |
| Project report PDF (8-10 pages) | `Crystal_Escape_Report.docx` / `.pdf` (screenshots to be inserted by the team) |
| Demo video 2-5 min | `docs/DEMO_VIDEO_PLAN.md` |
| GitHub repo with code, assets, README | This repository |
| Team contribution sheet | `docs/TEAM_CONTRIBUTION.md` |
| Final presentation 5-7 min | `docs/PRESENTATION_AND_QA.md` |

## D. Our proposal's features

| Proposal feature | Where |
|---|---|
| 3D environment with walls, platforms, obstacles | Builder `BuildEnvironment()` |
| Third-person camera | `CameraController` |
| Player keyboard controls | `PlayerController` |
| Five magical crystals in different places | `CrystalPositions` array in the builder; `Crystal` prefab |
| Crystals rotate continuously | `SimpleAnimation` on `Crystal` |
| Collision detection (player, walls, obstacles, crystals) | `CharacterController` + colliders; trigger in `CrystalCollectible` |
| Scoring counter | `CrystalManager` + `UIManager` ("Crystals Collected: x / 5") |
| Exit portal unlocked after 5 crystals | `PortalController.Unlock()` |
| Winning screen | `UIManager` win panel, `GameManager.WinGame()` |
| Visual effects: materials, colours, lights | Materials, emission, point lights, fog |

## E. Detailed game requirements (the project brief)

| Requirement | Where |
|---|---|
| Exactly 5 crystals; counter updates automatically; each collected once | `CrystalCollectible.isCollected`, `CrystalManager` (warns if the scene does not have 5) |
| Portal locked until 5 crystals, changes colour when unlocked, notification | `PortalController.ApplyColor`, `UIManager.OnAllCrystalsCollected` |
| Player cannot leave the map | Floor + 6 m walls; respawn if y < -10 |
| Main menu: title, Start, How to Play, Exit | `MainMenu` scene, `MenuController` |
| How to Play screen | `MenuController.ShowHowToPlay` |
| HUD: counter, objective, portal status | `UIManager` |
| Win screen: "YOU ESCAPED!", message, Restart, Main Menu | `UIManager` win panel |
| Pause with ESC: Resume, Restart, Main Menu | `PauseMenu`, `GameManager` |
| Scenes: MainMenu, GameScene, win as a panel; start scene set | Builder; Build Settings index 0 = MainMenu |
| No external/paid assets | Primitives + generated textures only |
| Camera does not clip through walls | `CameraController.GetFreeDistance()` |

## F. Known limitations (honest notes)

- The scenes are generated by the editor script on first open (they were not produced inside Unity by the author of the code). The generated project must be run once and checked with `TEST_CHECKLIST.md`.
- No gameplay screenshots exist yet; take them from the running game and insert them into the report.
- Player animation is a procedural bob/squash, not a skeletal animation.
- No audio (not required).

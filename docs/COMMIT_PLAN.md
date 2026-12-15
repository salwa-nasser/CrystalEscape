# Suggested Git Commit Plan

Goal: the history shows real contributions from all three members. Each person commits **their own** files from their own account. Use short branches if you like (`feature/player`, `feature/crystals`, `feature/ui`) and merge into `main`.

## Setup (Salwa)
1. `git init`, add `.gitignore` (Unity), `README.md`. Commit: "Initial commit: Unity project, gitignore, README".
2. Push to GitHub and add Malak and Nada as collaborators.

## Malak - Player and Camera
3. "Add GameInput wrapper for keyboard and mouse" (`GameInput.cs`)
4. "Add PlayerController with WASD movement and jump"
5. "Add CameraController: third-person orbit camera"
6. "Camera: wall collision and perspective projection setup"
7. "Player: walk bob and squash/stretch animation; respawn if fallen"

## Nada - Mechanics
8. "Add SimpleAnimation (rotate, bob, pulse)"
9. "Add CrystalCollectible with trigger collection"
10. "Add CrystalManager with counter events"
11. "Add PortalController: locked/unlocked look and animation"
12. "Add GameManager: pause, win, restart, main menu"

## Salwa - Environment and UI
13. "Add CrystalEscapeBuilder: materials and textures"
14. "Builder: arena, platforms, obstacles, decorations, lighting"
15. "Builder: prefabs (Player, Crystal, Portal) and GameScene"
16. "Add UIManager and HUD"
17. "Add MenuController and main menu scene"
18. "Add PauseMenu and winning screen"

## Integration (everyone)
19. "Commit generated scenes, materials, prefabs (with .meta files)" (Salwa)
20. "Fix bugs found during testing" (each member fixes bugs in their own area)
21. "Add docs: checklist, test results, demo plan" (all)
22. "Add report and screenshots" (all)

Tips: commit the `.meta` files, never commit `Library/`, `Temp/` or `Logs/` (already in `.gitignore`). In Unity set **Edit > Project Settings > Editor > Asset Serialization = Force Text** and **Version Control = Visible Meta Files**.

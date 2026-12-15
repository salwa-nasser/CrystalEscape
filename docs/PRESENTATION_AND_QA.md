# Final Presentation (5-7 minutes) and Instructor Q&A

## Outline (about 6 minutes, 8 slides)

| Slide | Time | Speaker | Content |
|---|---|---|---|
| 1. Title | 0:20 | Malak | Crystal Escape, team, tools (Unity 6.4, C#, GitHub) |
| 2. Idea and objective | 0:40 | Nada | Story, goal: 5 crystals -> unlock portal -> escape |
| 3. Main features | 0:40 | Nada | Third-person camera, collection, counter, portal, pause, win screen |
| 4. Graphics techniques | 1:20 | Malak / Salwa | Model-View-Projection, translate/rotate/scale, lighting and shading, materials and textures, animation |
| 5. Important scripts | 1:00 | each own | `PlayerController`, `CameraController`, `CrystalManager` + events, `PortalController`, `UIManager` |
| 6. Live demo | 1:30 | all | Play: move, camera, collect 5, unlock, win |
| 7. Team contributions | 0:30 | Salwa | Sheet from `TEAM_CONTRIBUTION.md`, GitHub commits |
| 8. Conclusion / Q&A | 0:20 | all | What we learned, thank you |

Tip: start the game before the presentation so it is ready, and keep the report open for screenshots as a backup.

## Likely questions and short answers

**3D transformations - what are they and where are they used?**
Translation moves an object, rotation turns it, scaling changes its size. Every object has a Transform with position, rotation and scale. Translation: `CharacterController.Move()` in `PlayerController` and the crystal bobbing in `SimpleAnimation`. Rotation: `transform.Rotate()` makes crystals and the portal ring spin. Scaling: crystals and the portal pulse, the player squashes when jumping, and walls/floor are cubes scaled to size.

**What are Model, View and Projection?**
Model matrix: object space -> world space (from the object's Transform). View matrix: world -> camera space (from the camera's position and rotation). Projection matrix: camera space -> screen, perspective so far things look smaller. Final position = Projection x View x Model x vertex. Unity builds these matrices from our Transforms and from the camera's field of view (60 degrees, set in `CameraController.ConfigureProjection()`).

**How does the camera system work?**
`CameraController` stores yaw and pitch. The mouse changes them each frame in `LateUpdate()`. The camera is placed 6 m behind the player's head along that rotation and looks at the player. A SphereCast pulls the camera closer if a wall is in the way, and pitch is clamped (-10 to 55 degrees) to avoid odd angles.

**Why LateUpdate?** It runs after the player has moved in `Update()`, so the camera always uses the newest position and does not jitter.

**How does lighting and shading work?**
A directional light (moonlight) lights the whole scene and casts soft shadows; point lights add coloured glow to crystals and the portal. Unity's Lit shader calculates diffuse light (surface brightness depends on the angle to the light) and specular highlights (shiny spots, controlled by Smoothness and Metallic). It is a physically based version of the Phong idea.

**What materials and textures did you use?**
15 materials with different colours, metallic and smoothness values. The floor and walls also have textures (generated tile and brick images) with tiling (texture mapping with UV coordinates). Crystals and the portal use emission to glow.

**What animation is in the game?**
Crystals spin, bob and pulse (`SimpleAnimation`). The portal ring spins and the disc pulses, faster when unlocked. The player bobs while walking and squashes/stretches when jumping.

**How does collision detection work?**
The player has a `CharacterController`, which collides with walls, obstacles and platforms (they have colliders) and slides along them. Crystals and the portal have *trigger* colliders: `OnTriggerEnter` is called when the player enters, and that is how a crystal is collected or the portal is entered.

**How does the game logic work?**
`CrystalCollectible` calls `CrystalManager.CollectCrystal()`. The manager increases the count and raises events. `UIManager` listens and updates the counter; when all 5 are collected `PortalController.Unlock()` changes the portal colour. When the player enters the unlocked portal, `GameManager.WinGame()` sets the state to Won, which freezes time (`Time.timeScale = 0`) and shows the win screen.

**How do you stop a crystal being collected twice?**
A `isCollected` flag, and the object is destroyed immediately.

**How does pause work?**
ESC toggles `GameManager` between Playing and Paused. `Time.timeScale = 0` freezes movement and animation; the cursor is unlocked and the pause panel shows.

**Why Unity primitives and no downloaded models?**
The project requirement allowed primitives, it keeps the game lightweight and every object can be explained in terms of cubes, spheres, cylinders and capsules.

**What is the render pipeline and is it working?**
Unity's built-in render pipeline (URP in the default Unity 6 template) runs automatically every frame: culling, lighting, shadows, drawing, post effects. We use it correctly by assigning the right Lit shader to our materials (`FindLitShader()`).

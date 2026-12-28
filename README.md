# FPS Shooter

A small 3D first-person shooter prototype built with Unity. The project is in active development; the current playable scene is `Assets/Scenes/Main.unity`.

## Current game status

- First-person movement, mouse look, jumping, and sprinting use Unity's Starter Assets controller.
- The player has a pistol with a shooting animation and muzzle flash. Shots use a forward physics raycast, spawn a hit effect, and damage enemies they hit.
- Robot enemies use a NavMesh Agent to pursue the player. Each enemy starts with 3 health and is removed when its health reaches zero.
- The Main scene contains a small test environment, several robot enemies, a crosshair, and baked NavMesh data.
- `Main` is the only scene currently enabled in the build settings.

## Controls

| Action | Input |
| --- | --- |
| Move | WASD or arrow keys |
| Look | Mouse |
| Jump | Space |
| Sprint | Left Shift |
| Shoot | No Shoot binding is present in the project's input actions asset yet |

## Run in Unity

Open the project with Unity **6000.5.1f1** and play the `Main` scene. The project uses the Universal Render Pipeline, the Input System, and AI Navigation.

## Known gaps

- There is no round, objective, score, health, or win/lose loop yet.
- Enemies pursue the player but do not attack or deal damage.
- Shooting has no ammunition, reload, cooldown, or impact feedback beyond the hit effect.
- The weapon script listens for a Shoot input callback, but the current input actions asset does not define a Shoot action, so firing is not fully wired through the listed controls.
- There is no in-game menu or settings screen.

# Technical Design

## Hardware limits (development machine)
Xeon W-10885M, 16 GB RAM, Quadro T1000 Max-Q 4 GB, NVMe SSD, Ubuntu 26.04, GNOME Wayland.
The project lives on an NTFS data drive because the system drive is nearly full.

## Architecture
- Original content in `Assets/_Project/`, third-party content in `Assets/ThirdParty/`.
- One script folder per feature module. Keep modules decoupled; add assembly definitions when the first scripts land.
- No empty placeholder scripts.

## URP configuration (PC quality level, `Assets/Settings/PC_RPAsset.asset`)
| Setting | Value |
|---|---|
| Rendering path | Forward |
| HDR | Off |
| MSAA | 2x |
| Render scale | 0.80 |
| SRP Batcher | On |
| Main light shadows | On, 1024, 2 cascades |
| Additional light shadows | Off |
| Opaque texture | Off |
| SSAO renderer feature | Off |
| Realtime GI | Off (baked GI on) |
| VSync count | 2 (30 FPS on a 60 Hz display) |
| Default window | 1280x720 |

A hard 30 FPS cap (`Application.targetFrameRate`) needs a bootstrap script; deferred to a later phase.
These are starting values. Performance has not been measured.

## Packages
| Package | Version | Use |
|---|---|---|
| Universal RP | 17.7.0 | Rendering |
| Input System | 6.7.0 | Input |
| Cinemachine | 6.7.0 | Cameras |
| Timeline | 6.7.0 | Cinematics |
| ProBuilder | 6.1.4 | Level blockout |
| Test Framework | 1.9.0 | Tests |
| uGUI | 2.7.0 | UI |
| Visual Studio Editor | 2.0.29 | VS Code support |
| Unity Pipeline | 1.2.0 | Unity CLI automation |
| MCP for Unity | git, `#main` | Editor automation |

Removed template extras: AI Assistant, AI Inference, Version Control, Rider.
AI Navigation: add only when needed. Starter Assets Third Person Controller: evaluate in the player phase.

## Budgets (initial targets, not verified)
| Item | Budget |
|---|---|
| Frame time | 33 ms |
| VRAM | under 3 GB |
| Draw calls per frame | under 1500 |
| Visible triangles | under 1 million |
| Hero character | under 40k triangles |
| Textures | 2K maximum for hero assets, 1K or less for props |
| Realtime shadow lights | 1 |

## Interaction (Part 3)
- `IInteractable`: `Prompt` (empty or null means not targetable) and `Interact(KeyRing)` returning a feedback message.
- `PlayerInteractor`: nearest interactable within 1.6 m, in front of the player, not blocked by geometry. Key: E.
- `KeyRing` holds card IDs. `Door`, `PowerSwitch`, `AccessCardPickup` implement the interface.
- `InteractionPromptUI` is a placeholder (IMGUI) until the real UI exists.
- Test scene: `Assets/_Project/Scenes/InteractionTest.unity`.

Not in this part: saving game state, examine view, journal, sounds.

## Examine view and saving (Part 3)
- `IExaminable` objects (station log, access card) open `ExamineViewer`; E closes it. Movement and camera freeze.
- `SaveSystem`: one slot, `save.json` in `Application.persistentDataPath`. F5 saves, F9 loads.
- Saved: player position and view, cards, and every `ISaveable` (door, switch, card pickup), keyed by object name.
- Not saved: crouch state, open examine view. Object names must be unique in a scene.

## Dialogue and investigation (Part 4)
- `Conversation` holds lines and choices; a choice can require a clue. Plays from line 0 once, then from `repeatStart`.
- `DialogueRunner`: E advances, 1-3 pick a choice. Player is frozen.
- `Journal` holds clues (no duplicates); `JournalView` toggles with Tab. Clues and heard conversations are saved.
- Screens are IMGUI placeholders. No voice, subtitles timing or branching flags beyond clues.
- Test loop: talk to ARIA, read the station log, ask her about the login, check the journal.
- Lines after "Then why did you say welcome back?" and the log's login entry are placeholder writing, not from the story notes.

## Chapter 1 level
`Assets/_Project/Scenes/Chapter1.unity`: docking bay (z 0-8), corridor (z 8-20), control room (z 20-26).
Order: airlock, access card (corridor, left wall), locked door, emergency power (control room), terminal.
`Examinable.requiredPower` keeps an object dead until a switch is on. Lights are realtime, without shadows; nothing
is baked. Daniel is still the placeholder capsule.

Standalone development build, 1280x720, power off, camera turning: 30.0 FPS capped (p99 33.6 ms), 1249 FPS
uncapped, 109 draw calls, 11k triangles, 369 MB process memory. GPU frame time unavailable.

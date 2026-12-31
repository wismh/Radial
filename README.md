# Radial

A hot-air balloon climbs through white obstacles. Drag the black hole to shred and swallow them before a fragment
touches the balloon.

The rules live in one plane, like in the 2D version (branch `feature/game`), and everything around that plane has
volume.

Unity 6000.3.29f1, URP. Open `Assets/_Project/Scenes/MainScene.unity` (or `BootstrapScene`) and press Play in a
portrait Game view. The mouse works as the finger.

## How to play

- Drag anywhere: the hole repeats the way of the finger.
- Pace matters. A slow hole eats everything, a quick one almost everything, and a hole that rushes by only nudges the
  matter and leaves it behind.
- White fragments are deadly for the balloon until they cross the rim of the hole. After that they are safe.
- Dark walls stop the fragments. The hole slides under them, the balloon passes over them.
- +1 for a fragment, +5 for a whole obstacle, +50 for a block without a single lost fragment.

## How it is built

| Assembly | What it does | Sees |
|----------|--------------|------|
| `Radial.Domain` | levels, generator, validator, run, score, feel timing. No engine references | nothing |
| `Radial.Simulation` | walls, hole, fragments: Burst jobs over native arrays | Domain |
| `Radial.Gameplay` | views, physics bodies, input, sound, haptics, UI, JSON, `RadialInstaller` | both |
| `Radial.Editor` | slicer, content tools | all |

`RunLoop` holds the order of a frame, `RunReferee` the rules, `FeelProfile` (an asset) what each event looks, sounds and
feels like.

**Fracture.** `Tools > Radial > Rebuild Shapes` cuts every shape into cells in the Editor. Full cells share one cube and
are drawn with instancing; cells cut by the outline keep their own mesh and go into one dynamic mesh. An obstacle shows
its whole model until the first bite.

**Volume.** Front faces lie in the plane of the rules (z = 0), the body goes 0.52 away from the player. `PlaneFrustum` is
an off-axis perspective: the plane fills the screen exactly, so a finger, a border and a collider are where they look,
while upper and lower sides open up with depth. Balls get a dome, also cut into closed pieces. The tumbling, the hop and
the fall into the funnel (`TumbleMotion`) are drawn only and never decide who wins.

**Models.** `Tools > Radial > Rebuild Models` makes the funnel, the balloon and the clouds by code (`ModelBaker`).

**Fragments.** Each has its own velocity. The hole only adds a pull towards its current centre, so on a turn a fragment
bends its way instead of following the finger. Outside the ring there is no pull and a strong drag: what the hole did not
keep up with stops where it was left. `HolePaceTests` holds the three paces.

**Light.** One directional light in the shaders and no shadow maps. A shadow is the body itself, flattened along the light
onto a plane behind the matter in a second pass (`RadialShadow.hlsl`). Every level takes the next palette of `SkyView`:
sky, tint of the obstacles and colour of the shaded sides.

## Levels

Obstacle → block → level. Everything is JSON in `Assets/_Project/Resources/Levels`:

- `Blocks/*.json` — one library for both kinds of levels. A new file is a new block, no code and nothing to register.
- `campaign.json` — static levels, played first and in this order.
- `Templates/*.json` — difficulty patterns such as easy → medium → easy. After the campaign a level is generated from two
  of them; the level number is the seed, so a retry always gets the same combination.

A block (`x` is −5…5, `y` counts from the bottom of the block):

```json
{
  "id": "example", "difficulty": "easy", "height": 8,
  "walls": [{ "pos": [-4.6, 4], "size": [0.33, 8], "rot": 0 }],
  "obstacles": [
    { "shape": "tile", "pos": [-3.4, 1.4], "repeat": { "columns": 6, "rows": 3, "step": [1.38, 1.38], "shift": 0 } },
    { "shape": "ball_l", "pos": [0, 6.4], "body": "dynamic", "gravity": 0.5,
      "activate": { "when": "distanceToBalloon", "value": 9 } },
    { "shape": "beam", "pos": [0, 5.2], "motion": { "type": "slideX", "amplitude": 1, "period": 3 } }
  ]
}
```

- Shapes: `tile cube slab brick beam beam_short ray ball_s ball_m ball_l hex triangle cross bracket`
- Motion: `slideX slideY rotate pendulum`. Activation: `onEnterScreen distanceToBalloon onTouched delay`.
- `Tools > Radial > Validate Content` reports typos, overlaps, thin walls and blocks that are too heavy.
  `Tools > Radial > Block Preview` draws a block.

## Android

`Tools > Radial > Build Android` makes `Builds/Radial.apk` (IL2CPP, ARM64). `Build Android with FPS Counter` makes
`Builds/Radial-fps.apk`: the same release build plus frames per second and the longest frame in the corner.

## Tests

Window > General > Test Runner. `Radial.Tests.EditMode` covers rules, generator, simulation, slicer and all level files;
`Radial.Tests.PlayMode` plays the real scene through a virtual mouse.

## Layout

| Path | What lives here |
|------|-----------------|
| `Assets/_MyToolkit/` | Shared tools. Do not put game-specific code here. |
| `Assets/_Project/` | This game: scripts, scenes, art, audio, generated constants. |
| `Assets/Plugins/` | Zenject, UniTask, DOTween, Odin Inspector |
| `Assets/BetterFolders/` | Project-window folder colors |

Play mode starts at `BootstrapScene` (Build Settings index 0) and loads `MainScene`. Toolbar Shortcuts has Bootstrap Play plus buttons for those scenes.

## `_MyToolkit` modules

All namespaces are `MyToolkit.<Module>` (Editor code: `MyToolkit.<Module>.Editor`). Runtime:

- **AssetLoader** — Addressables + Resources facade
- **Audio** — music, SFX pool, looping SFX, mixer volumes
- **Save** — generic `SaveService<T>`, JSON, migrations
- **SceneLoader** — built-in + Addressables scenes
- **StateMachine** — lightweight state machine
- **UI** — screens, tabs, input rebind, button sounds
- **Registry** — typed scene registries (`ComponentRegistry`)
- **ParticleFx** — pooled VFX
- **DamagePopup** — pooled damage numbers
- **Steam** — Steamworks.NET wrapper (not wired by default)
- **ApplicationLifecycle** — pause / quit / per-second tick
- **Global** (`MyToolkit`) — `Result`, logger, `AsyncGetter`

Editor: source generators (scenes in build, addressable constants, prefab names), custom code-gen, Toolbar Shortcuts.

Assemblies: `MyToolkit.Runtime` (`Scripts/` except `Editor/`), `MyToolkit.Editor`, `MyToolkit.Tests.EditMode` (`Tests/EditMode`). The toolkit must not reference game code: the game implements `ISceneCatalog` (see `_Project/Scripts/Runtime/Gameplay/Bootstrap/SceneCatalog.cs`) and binds it before `SceneLoaderServiceInstaller.Install`. Run the tests from Window > General > Test Runner (EditMode).

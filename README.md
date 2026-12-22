# Sokoban 2D — Grid Puzzle with Level Inversion

A 2D puzzle game developed in Unity and C#. It combines tile-based movement and box pushing with devices that change the state of level elements. Solving each level requires navigating the environment, moving obstacles, and activating the configuration that opens the way to the goal.

## Gameplay

### Features

- **Tile-based movement** with collision checks for the player and boxes.
- **Chain pushing**: pushing one box can move another if there is enough space.
- **Inversion devices** that change how certain level elements behave. Reactive walls can stop blocking the way, and reactive goals can enable the win condition.
- **Hazards and player states** with animation transitions between alive and dead.
- **Turn-based undo**, based on snapshots of registered objects and animated with DOTween.
- **Level progression**, an opening tutorial, a main menu, and screen transitions.
- **2D presentation** with animations, particles, a Cinemachine camera, and URP lighting.

### Controls

| Action | Key |
| --- | --- |
| Move | `W`, `A`, `S`, `D` or arrow keys |
| Undo the last move | `Z` |
| Navigate/confirm in the menu | Direction keys and `Enter`; the mouse can also be used |

## Project

### Open the project

1. Open the project in Unity Hub with **Unity 6.3.9f1** (`6000.3.9f1`), the version specified in `ProjectSettings/ProjectVersion.txt`.
2. Let Unity resolve the packages declared in `Packages/manifest.json`.
3. Open `Assets/Scenes/Menu.unity` and press **Play**.

The `Menu` and `Game` scenes are included in Unity Build Settings. The repository contains the source project; it does not include an executable build.

### Implementation

#### Movement and pushing

`InputManager` reads `Player/Move` (WASD, arrow keys, or stick). `PlayerMove` validates the direction with 2D raycasts and animates the step with DOTween. `PushableObject.Push` checks chains of boxes recursively:

```csharp
RaycastHit2D hit = Physics2D.Raycast(_tr.position, dir, squares * 0.5f, _boxMask);
if (hit.collider)
{
    if (!_gameManager.GetPushableByObj(hit.collider.gameObject)
        .Push(dir, squares, target, moveDuration))
        return false;
}
```

#### Reactive inversion

`ChangeLayout` activates or deactivates the inverter zone. `ReactiveCaller` sends changes through `IInverterReactive`:

```csharp
public class Wall : MonoBehaviour, IInverterReactive
{
    private bool _inverted;

    public bool IsWalling()
    {
        return !_inverted;
    }

    public void OnInversionChanged(bool isInverted)
    {
        _inverted = isInverted;
    }
}
```
 Each component applies its own rule. For example, `Wall` determines whether it blocks movement as follows:

```csharp
public bool IsWalling()
{
    return !_inverted;
}

public void OnInversionChanged(bool isInverted)
{
    _inverted = isInverted;
}
```

#### Snapshots

Each accepted move (once the movement tween finishes) saves the player, its animation, and the level's `ISnapshotable` components to a snapshot stack.
```csharp
public void SaveSnapshot(GameObject player)
    {
        List<SnapshotEntry> currentTurn = ListPool<SnapshotEntry>.Get();

        if (player.TryGetComponent<PlayerState>(out var playerState))
        {
            currentTurn.Add(new SnapshotEntry(playerState, playerState.GetCurrentState()));
        }
        if (player.transform.GetChild(0).TryGetComponent<AnimationController>(out var animationController))
        {
            currentTurn.Add(new SnapshotEntry(animationController, animationController.GetCurrentState()));
        }
        foreach (var entity in _currentLevelSnapshotables)
        {
            currentTurn.Add(new SnapshotEntry(entity, entity.GetCurrentState()));
        }

        _history.Push(currentTurn);
    }
```
When undoing, states are compared and modified objects are restored within a DOTween sequence:

```csharp
public interface ISnapshotable
{
    UndoManager.ObjectState GetCurrentState();
    void RestoreState(UndoManager.ObjectState state, Sequence seq, float duration);
}
```
```csharp
foreach (var entry in lastTurn)
{
    if (entry.Entity.GetCurrentState() == entry.State) continue;
    entry.Entity.RestoreState(entry.State, undoSequence, _undoDuration);
}
```
#### Levels
Levels are prefabs listed in [`Levels.asset`](Assets/Scripts/Objects/Levels.asset). `Level` collects boxes, the camera, and snapshotable components; `LevelManager` instantiates the prefab and notifies `GameManager` and `UndoManager` of the change.
```csharp
private GameObject InstantiateLevel(GameObject player)
    {
        GameObject levelObj = Instantiate(_levels.GetLevelById(_currentLevelId), Vector3.zero, Quaternion.identity);
        _currentLevel = levelObj.GetComponent<Level>();
        
        player.transform.position = _currentLevel.GetPlayerSpawn().position;

        LevelInfo info = new LevelInfo()
        {
            Id = _currentLevelId,
            PushableObjects = _currentLevel.GetBoxesInLevel(),
            SnapshotableObjects = _currentLevel.GetSnapshotables(),
            LevelCamera = _currentLevel.GetLevelCamera()
        };
        
        _onLevelLoaded?.Invoke(info);
        
        return levelObj;
    }
```
#### URP, shaders, and post-processing

The project configures URP with the 2D renderer in [`UniversalRP.asset`](Assets/Settings/UniversalRP.asset) and [`Renderer2D.asset`](Assets/Settings/Renderer2D.asset). The renderer runs three active `FullScreenPassRendererFeature` passes: [`GridTransition`](Assets/Materials/GridTransition.shadergraph), [`Bazel`](Assets/Materials/Bazel.shadergraph), and [`Scanlines`](Assets/Materials/Scanlines.shadergraph). `TransitionManager` animates the global `_progress` property to control the transition shader. The Shader Graphs [`Background_0`](Assets/Materials/Background_0.shadergraph), [`Background_1`](Assets/Materials/Background_1.shadergraph), and [`Background_2`](Assets/Materials/Background_2.shadergraph) are used as background materials in level prefabs.

The visual inversion effect uses the HLSL shader [`InvertedAhoraSiQueSi.shader`](Assets/Materials/InvertedAhoraSiQueSi.shader). It outputs white and configures blending to invert the color already on screen:

```hlsl
Blend OneMinusDstColor Zero
ZWrite Off
Cull Off
// The fragment outputs white; blending produces 1 - destination color.
```

The `Menu` and `Game` scenes share the [`Global Volume Profile`](Assets/Scenes/Game/Global%20Volume%20Profile.asset), with Bloom, Vignette, Film Grain, and Lens Distortion.

#### Main files

| Area | Code |
| --- | --- |
| Game state, death, and scene transitions | [`GameManager.cs`](Assets/Scripts/Managers/GameManager.cs) |
| Player input and movement | [`InputManager.cs`](Assets/Scripts/Managers/InputManager.cs), [`PlayerMove.cs`](Assets/Scripts/PlayerMove.cs) |
| Box pushing and restoration | [`PushableObject.cs`](Assets/Scripts/Snapshots/PushableObject.cs) |
| Turn history | [`UndoManager.cs`](Assets/Scripts/Managers/UndoManager.cs), [`ISnapshotable.cs`](Assets/Scripts/Interfaces/ISnapshotable.cs) |
| Inversion and reactive rules | [`ChangeLayout.cs`](Assets/Scripts/Snapshots/ChangeLayout.cs), [`ReactiveCaller.cs`](Assets/Scripts/ReactiveCaller.cs), [`Wall.cs`](Assets/Scripts/Wall.cs), [`GoalComponent.cs`](Assets/Scripts/GoalComponent.cs) |
| Level data and loading | [`Levels.asset`](Assets/Scripts/Objects/Levels.asset), [`Levels.cs`](Assets/Scripts/Objects/Levels.cs), [`LevelManager.cs`](Assets/Scripts/Managers/LevelManager.cs), [`Level.cs`](Assets/Scripts/Level.cs) |

### Technologies

- C# and Unity 6 (2D project using URP)
- Unity Input System
- DOTween
- Cinemachine
- TextMesh Pro
- ScriptableObjects, prefabs, events, and Unity components
- Shaders and Shader Graph

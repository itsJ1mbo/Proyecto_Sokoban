# Sokoban 2D — rompecabezas con inversión del nivel

Proyecto de puzzle 2D desarrollado en Unity y C#. Combina movimiento por casillas y empuje de cajas con dispositivos que modifican el estado de elementos del escenario. La resolución requiere navegar el nivel, mover obstáculos y activar la configuración que permite llegar a la meta.

## Juego

### Qué incluye

- **Movimiento por casillas** con comprobación de colisiones para el jugador y las cajas.
- **Empuje encadenado de cajas**: al empujar una caja, esta puede desplazar otra si el espacio lo permite.
- **Dispositivos de inversión** que cambian la reacción de ciertos elementos del nivel. Los muros configurados como reactivos pueden dejar de bloquear el paso y las metas reactivas pueden habilitar la condición de victoria.
- **Peligros y estado del jugador** con transiciones de animación entre vida y muerte.
- **Deshacer por turnos**, basado en snapshots de los objetos registrados y animado con DOTween.
- **Progresión por niveles**, tutorial inicial, menú principal y transiciones de pantalla.
- **Presentación 2D** con animaciones, partículas, cámara Cinemachine e iluminación URP.

### Controles

| Acción | Tecla |
| --- | --- |
| Mover | `W`, `A`, `S`, `D` o flechas |
| Deshacer el último movimiento | `Z` |
| Navegar/confirmar en el menú | Teclas de dirección y `Enter`; también se puede usar el ratón |

## Proyecto

### Abrir

1. Abre el proyecto desde Unity Hub con **Unity 6.3.9f1** (`6000.3.9f1`), la versión indicada en `ProjectSettings/ProjectVersion.txt`.
2. Deja que Unity resuelva los paquetes declarados en `Packages/manifest.json`.
3. Abre `Assets/Scenes/Menu.unity` y pulsa **Play**.

Las escenas `Menu` y `Game` están incluidas en la configuración de Build de Unity. El repositorio contiene el proyecto fuente; no incluye una build ejecutable.

### Implementación

#### Movimiento y empuje

`InputManager` lee `Player/Move` (WASD, flechas o stick). `PlayerMove` valida la dirección con raycasts 2D y anima el paso con DOTween. `PushableObject.Push` comprueba cajas en cadena mediante recursión:

```csharp
RaycastHit2D hit = Physics2D.Raycast(_tr.position, dir, squares * 0.5f, _boxMask);
if (hit.collider)
{
    if (!_gameManager.GetPushableByObj(hit.collider.gameObject)
        .Push(dir, squares, target, moveDuration))
        return false;
}
```

#### Inversión reactiva

`ChangeLayout` activa o desactiva la zona del inversor. `ReactiveCaller` notifica cambios mediante `IInverterReactive`:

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
 Cada componente aplica su regla. Por ejemplo, `Wall` decide si bloquea así:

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

Cada movimiento aceptado (una vez termina el tween de movimiento) guarda el jugador, su animación y los componentes `ISnapshotable` del nivel en una pila de snapshots. 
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
Al deshacer, se comparan estados y se restauran los objetos modificados dentro de una secuencia DOTween:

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
#### Niveles
Los niveles son prefabs enumerados en [`Levels.asset`](Assets/Scripts/Objects/Levels.asset). `Level` recopila cajas, cámara y componentes snapshotables; `LevelManager` instancia el prefab y notifica el cambio a `GameManager` y `UndoManager`.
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
#### URP, shaders y postprocesado

El proyecto configura URP con el renderer 2D en [`UniversalRP.asset`](Assets/Settings/UniversalRP.asset) y [`Renderer2D.asset`](Assets/Settings/Renderer2D.asset). Este último ejecuta tres `FullScreenPassRendererFeature` activos: [`GridTransition`](Assets/Materials/GridTransition.shadergraph), [`Bazel`](Assets/Materials/Bazel.shadergraph) y [`Scanlines`](Assets/Materials/Scanlines.shadergraph). `TransitionManager` anima la propiedad global `_progress` para controlar el shader de transición. Los Shader Graph [`Background_0`](Assets/Materials/Background_0.shadergraph), [`Background_1`](Assets/Materials/Background_1.shadergraph) y [`Background_2`](Assets/Materials/Background_2.shadergraph) se usan en prefabs de nivel como materiales de fondo.

Para el efecto de inversión visual se usa el shader HLSL [`InvertedAhoraSiQueSi.shader`](Assets/Materials/InvertedAhoraSiQueSi.shader). Emite blanco y configura el blend para invertir el color que ya hay en pantalla:

```hlsl
Blend OneMinusDstColor Zero
ZWrite Off
Cull Off
// El fragment devuelve blanco; el blend produce 1 - color_destino.
```

Las escenas `Menu` y `Game` comparten el [`Global Volume Profile`](Assets/Scenes/Game/Global%20Volume%20Profile.asset), con Bloom, Vignette, Film Grain y Lens Distortion.

#### Archivos principales

| Área | Código |
| --- | --- |
| Estados de partida, muerte y cambio de escena | [`GameManager.cs`](Assets/Scripts/Managers/GameManager.cs) |
| Entrada de jugador y movimiento | [`InputManager.cs`](Assets/Scripts/Managers/InputManager.cs), [`PlayerMove.cs`](Assets/Scripts/PlayerMove.cs) |
| Empuje y restauración de cajas | [`PushableObject.cs`](Assets/Scripts/Snapshots/PushableObject.cs) |
| Historial de turnos | [`UndoManager.cs`](Assets/Scripts/Managers/UndoManager.cs), [`ISnapshotable.cs`](Assets/Scripts/Interfaces/ISnapshotable.cs) |
| Inversión y reglas reactivas | [`ChangeLayout.cs`](Assets/Scripts/Snapshots/ChangeLayout.cs), [`ReactiveCaller.cs`](Assets/Scripts/ReactiveCaller.cs), [`Wall.cs`](Assets/Scripts/Wall.cs), [`GoalComponent.cs`](Assets/Scripts/GoalComponent.cs) |
| Datos y carga de niveles | [`Levels.asset`](Assets/Scripts/Objects/Levels.asset), [`Levels.cs`](Assets/Scripts/Objects/Levels.cs), [`LevelManager.cs`](Assets/Scripts/Managers/LevelManager.cs), [`Level.cs`](Assets/Scripts/Level.cs) |

### Tecnologías

- C# y Unity 6 (proyecto 2D con URP)
- Unity Input System
- DOTween
- Cinemachine
- TextMesh Pro
- ScriptableObjects, prefabs, eventos y componentes de Unity
- Shader y Shader Graph

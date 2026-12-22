# Coroutines Utilities

The **Coroutines Utilities** module provides cached yield instructions for Unity coroutines, reducing per-frame allocations for the most common wait operations.

---

## 1. `PsigenVision.Utilities` Namespace

### Classes:
- **`WaitFor`**

---

### `WaitFor`

#### Overview
**`WaitFor`** is a static utility class that centralizes and caches common coroutine yield instructions. Rather than allocating a new `WaitForSeconds` or `WaitForFixedUpdate` every time a coroutine suspends, `WaitFor` returns shared instances — eliminating redundant allocations for the most frequently used wait types.

Time-based delays (`Seconds`) are cached in a dictionary keyed by duration with floating-point tolerance (`Mathf.Epsilon`), so identical or near-identical durations resolve to the same cached object. Durations shorter than the current target frame interval return `null`, which Unity treats as a single-frame wait.

> Inspired by [git-amend's Unity Utils](https://github.com/adammyhre/Unity-Utils).

#### Members
- **Properties**:
    - `WaitForFixedUpdate FixedUpdate`: Cached singleton. Use when a coroutine must resume after Unity's fixed update step.
    - `WaitForEndOfFrame EndOfFrame`: Cached singleton. Use when a coroutine must resume after rendering for the current frame is complete.
- **Methods**:
    - `WaitForSeconds Seconds(float seconds)`: Returns a cached `WaitForSeconds` for the given duration. Returns `null` (single-frame wait) if `seconds < 1f / Application.targetFrameRate`.

#### Example Usage
```c#
IEnumerator SpawnRoutine()
{
    yield return WaitFor.FixedUpdate;        // wait one fixed step
    yield return WaitFor.Seconds(2f);        // wait 2 seconds (cached)
    yield return WaitFor.EndOfFrame;         // wait until end of frame

    Debug.Log("Spawn complete.");
}
```

#### Notes
- The `Seconds` cache is initialized with capacity for 100 entries. It grows automatically if more unique durations are requested.
- Requesting the same duration from multiple coroutines is safe — the returned instance is shared and read-only from Unity's perspective.
- The `null` fallback for sub-frame durations ensures the coroutine still advances rather than hanging indefinitely.
- `FloatComparer` uses `Mathf.Epsilon` as its tolerance. Durations differing only by floating-point rounding will share a cache entry; this is intentional.

---
### `RoutineHelpers`

#### Overview
**`RoutineHelpers`** is a collection of utility methods for working with coroutines in Unity. Its primary purpose is to encapsulate very common implementations of coroutines into less verbose methods and reduce boilerplate code.

#### Members
- **Methods**
    - `WaitForSeconds Seconds(float seconds)`: Returns a cached `WaitForSeconds` for the given duration. Returns `null` (single-frame wait) if `seconds < 1f / Application.targetFrameRate`.
    - `IEnumerator WaitToInvoke(float duration, Action onReachedDuration)`: Waits for the specified duration and then invokes the callback.
    - `IEnumerator WaitToInvoke<T>(float duration, Action<T> onReachedDuration, T arg)`: Waits for the specified duration and then invokes the callback with the provided argument.
    - `IEnumerator WaitToInvoke<T1, T2>(float duration, Action<T1, T2> onReachedDuration, T1 arg1, T2 arg2)`: Waits for the specified duration and then invokes the callback with the provided arguments.
    - `IEnumerator WaitToInvoke<T1, T2, T3>(float duration, Action<T1, T2, T3> onReachedDuration, T1 arg1, T2 arg2, T3 arg3)`: Waits for the specified duration and then invokes the callback with the provided arguments.
    - `IEnumerator WaitToInvoke<T1, T2, T3, T4>(float duration, Action<T1, T2, T3, T4> onReachedDuration, T1 arg1, T2 arg2, T3 arg3, T4 arg4)`: Waits for the specified duration and then invokes the callback with the provided arguments.
    - `IEnumerator WaitToInvoke<T1, T2, T3, T4, T5>(float duration, Action<T1, T2, T3, T4, T5> onReachedDuration, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5)`: Waits for the specified duration and then invokes the callback with the provided arguments.

#### Example Usage

```csharp
IEnumerator SequencedCoroutine()
{
    yield return StartCoroutine(WaitToInvoke(1f, CallElevator));
    yield return StartCoroutine(WaitToInvoke(4f, SelectFloor, 1));
    yield return StartCoroutine(WaitToInvoke(2f, OpenDoor));
    yield return StartCoroutine(WaitToInvoke(1f, CloseDoor));
    yield return StartCoroutine(WaitToInvoke(0.5f, PlayFX, "DoorCloseSound", particlePrefab));
}
```

#### Notes
- WaitToInvoke methods take in a delegates for callbacks. Passing a delegate has a slightly higher performance cost due to heap allocations and indirect invocation, though the difference is usually negligible unless done at high frequency. Avoid using delegates in hotpaths to if performance begins to suffer.

---
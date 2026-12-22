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

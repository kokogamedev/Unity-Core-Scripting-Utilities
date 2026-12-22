# Collections Utilities

The **Collections Utilities** module provides specialized collection types for performance-sensitive scenarios, particularly when both fast iteration and uniqueness guarantees are required simultaneously.

---

## 1. `PsigenVision.Utilities` Namespace

### Classes:
- **`FastUniqueList<T>`**

---

### `FastUniqueList<T>`

#### Overview
**`FastUniqueList<T>`** is a generic collection that guarantees uniqueness while preserving fast indexed access and contiguous iteration. It pairs a `List<T>` for cache-friendly for-loop iteration with a `HashSet<T>` as a constant-time uniqueness guard on `Add` and `Remove`.

Removal is O(1) (amortized) via a **swap-back** strategy: rather than shifting elements, the removed item is replaced by the last item in the list, and `RemoveAt(lastIndex)` is called. This means **element order is not preserved after removal**.

#### Members
- **Properties**:
    - `int Count`: The number of unique items currently in the collection.
    - `T this[int index]`: Read-only indexed access to the backing list. Enables zero-overhead for-loops.
- **Methods**:
    - `bool Add(T item)`: Adds the item if not already present. Returns `true` if added, `false` if already contained.
    - `bool Remove(T item)`: Removes the item if present using swap-back deletion. Returns `true` if removed, `false` if not found.

#### Example Usage
```c#
var listeners = new FastUniqueList<IUpdateListener>();

// Safe to call repeatedly — duplicates are silently rejected
listeners.Add(myListener);
listeners.Add(myListener); // no-op, returns false

// Zero-allocation iteration
for (int i = 0; i < listeners.Count; i++)
    listeners[i].Tick();

// O(1) removal — does not preserve order
listeners.Remove(myListener);
```

#### Notes
- Element order is **not stable** after removal. Do not rely on insertion order if any removals occur.
- `Remove` requires an `IndexOf` scan on the internal `List<T>`, making it O(n) in the worst case. For collections where removal performance is critical at large sizes, consider a dictionary-indexed approach.
- Equality and hash code semantics for `T` follow those of `HashSet<T>` — override `GetHashCode` and `Equals` on custom types to control uniqueness behavior.

---

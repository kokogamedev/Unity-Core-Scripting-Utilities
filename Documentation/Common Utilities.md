# Common Utilities

The **Common Utilities** module provides foundational tools and helpers for a variety of use cases ranging from hash computation and data structure manipulation to core type definitions and low-level operations. These utilities are designed to promote robustness and reusability across diverse parts of your project.

---

## 1. `PsigenVision` Namespace

### Classes/Interfaces:
- **`LifecycleTracker`** 
- **`SceneTracker`**
- **`IHaveGuid<T>`** *(Immutable GUID-based objects)*
- **`IHaveMutableGuid<T>`** *(Mutable GUID-based objects)*
- **`IHaveID<T>`** *(Immutable ID-based objects)*
- **`IHaveMutableID<T>`** *(Mutable ID-based objects)*
- **`IUnityComponent`**

---

### `LifecycleTracker`

#### Overview
**`LifecycleTracker`** is a static utility class that provides a unified application-quit event across both the Unity Editor and runtime builds. Because the Editor does not reset its scripting environment on recompilation, it abstracts over `Application.quitting` (runtime) and `EditorApplication.quitting` (editor) — exposing a single `applicationQuitting` event that other systems can safely subscribe to without worrying about environment differences.

It is initialized automatically via `[RuntimeInitializeOnLoadMethod]` at runtime and `[InitializeOnLoadMethod]` in the editor.

#### Members
- **Events**:
    - `Action applicationQuitting`: Raised when the application (or editor play session) is about to quit. Subscribers should perform cleanup here. The event is set to `null` after invocation to prevent memory leaks.

#### Example Usage
```c#
public static class MySystem
{
    [RuntimeInitializeOnLoadMethod]
    static void Initialize()
    {
        LifecycleTracker.applicationQuitting -= Cleanup;
        LifecycleTracker.applicationQuitting += Cleanup;
    }

    static void Cleanup()
    {
        LifecycleTracker.applicationQuitting -= Cleanup;
        // Release resources...
    }
}
```

#### Notes
- Always guard against double-subscription by unsubscribing before subscribing (e.g., `-=` then `+=`).
- Do not rely on `Application.quitting` directly in systems that need to work in the editor — use `applicationQuitting` instead.

---

### `SceneTracker`

#### Overview
**`SceneTracker`** is a static utility class that tracks the load status of every scene registered in the build settings. It maintains a persistent `NativeArray<int>` indexed by scene build index and exposes an event that fires whenever a scene's status changes. The class is auto-initialized before the first scene loads and cleans up its unmanaged memory on application quit via `LifecycleTracker`.

#### Members
- **Events**:
    - `Action<int, Status> OnStatusChanged`: Raised when a scene's status changes. Provides the scene's build index and its new `Status`.
- **Properties**:
    - `NativeArray<int> SceneStatus`: A read-only snapshot of the current status of every build-settings scene, indexed by build index. Values correspond to the `SceneTracker.Status` enum.
- **Methods**:
    - `Status GetStatus(int buildIndex)`: Returns the `Status` of the scene at the given build index. Returns `Status.Invalid` if the index is out of range.
    - `Status GetStatus(Scene scene)`: Returns the `Status` of the given `Scene` object. Returns `Status.Invalid` if the scene is not in the build settings.
- **Enum — `SceneTracker.Status`**:

    | Value | Int | Description |
    |---|---|---|
    | `Invalid` | 0 | Build index is out of range or uninitialized. |
    | `Unloaded` | 1 | Scene is not currently loaded in memory. |
    | `Loaded` | 2 | Scene is currently loaded and active. |

#### Example Usage
```c#
// Query status directly
SceneTracker.Status status = SceneTracker.GetStatus(1);
if (status == SceneTracker.Status.Loaded)
    Debug.Log("Scene 1 is loaded.");

// React to scene status changes
void OnEnable()
{
    SceneTracker.OnStatusChanged -= HandleStatusChanged;
    SceneTracker.OnStatusChanged += HandleStatusChanged;
}

void OnDisable()
{
    SceneTracker.OnStatusChanged -= HandleStatusChanged;
}

void HandleStatusChanged(int buildIndex, SceneTracker.Status newStatus)
{
    if (buildIndex == 2 && newStatus == SceneTracker.Status.Loaded)
        Debug.Log("Level scene finished loading.");
}
```

#### Notes
- `SceneTracker` is initialized with `RuntimeInitializeLoadType.BeforeSceneLoad`, so it is ready before any scene logic runs.
- `SceneStatus` is backed by a `NativeArray` allocated with `Allocator.Persistent`. It is automatically disposed on application quit — do not hold a reference to it across frames if the application may be quitting.
- Scenes not present in the build settings (build index `< 0`) are ignored and will return `Status.Invalid`.

---

### `IHaveGuid<T>`

#### Overview
The **`IHaveGuid<T>`** interface provides a contract for immutable GUID identifiers, ensuring uniquely identifiable objects. As the GUID is immutable, it prevents changes after being set (e.g., via a constructor or factory).

#### Members
- **Properties**:
    - `Guid ID`: The unique identifier for the object.
- **Implementation**:
    - The implementer must define the `ID` property initialized with an immutable GUID (via constructor/factory).
    - Equality comparison (via `IEquatable<T>`) ensures that objects of the same type have the same GUID.

#### Example Usage
```c#
public class ExampleClass : IHaveGuid<ExampleClass>
{
    public Guid ID { get; }

    public ExampleClass()
    {
        ID = Guid.NewGuid(); // GUID is immutable
    }

    public bool Equals(ExampleClass other) => other?.ID == this.ID;

    public override int GetHashCode() => ID.GetHashCode();
}
```

---

### `IHaveMutableGuid<T>`

#### Overview
The **`IHaveMutableGuid<T>`** interface supplements `IHaveGuid<T>` by introducing methods to explicitly change (`generate`) the GUID when necessary (e.g., for new instances or dynamic settings).

#### Members
- **Properties**:
    - `Guid ID`: The current identifier.
- **Methods**:
    - `Guid GenerateID()`: Regenerates the GUID and returns the new identifier.

#### Example Usage
```c#
public class ExampleClass : IHaveMutableGuid<ExampleClass>
{
    public Guid ID { get; private set; }

    public ExampleClass() { GenerateID(); }

    public Guid GenerateID()
    {
        ID = Guid.NewGuid();
        return ID;
    }

    public bool Equals(ExampleClass other) => other?.ID == this.ID;

    public override int GetHashCode() => ID.GetHashCode();
}
```

---

### `IHaveID<T>`

#### Overview
The **`IHaveID<T>`** interface defines immutable integer-based unique identifiers. IDs are typically generated using deterministic hashing functions like **FNV-1a** from a given string input.

#### Members
- **Properties**:
    - `int ID`: The unique identifier for the object.
- **Implementation**:
    - The implementer must ensure the ID is immutable.

#### Example Usage
```c#
public class ExampleClass : IHaveID<ExampleClass>
{
    public int ID { get; }

    public ExampleClass(string name)
    {
        ID = name.ComputeFNV1aHash(); // Generates immutable ID
    }

    public bool Equals(ExampleClass other) => other?.ID == this.ID;

    public override int GetHashCode() => ID.GetHashCode();
}
```

---

### `IHaveMutableID<T>`

#### Overview
The **`IHaveMutableID<T>`** extends `IHaveID<T>` by offering mechanisms to both **define an initial identifier based on input** and modify the identifier dynamically.

#### Members
- **Properties**:
    - `int ID`: The current identifier.
- **Methods**:
    - `int GenerateID(string name)`: Computes the ID based on the given string name and assigns it.
    - `int GenerateID()`: Overload to regenerate the ID without passing the name (if cached internally).

#### Example Usage
```c#
public class ExampleClass : IHaveMutableID<ExampleClass>
{
    public int ID { get; private set; }
    private string _cachedName;

    public ExampleClass(string name)
    {
        _cachedName = name;
        GenerateID(name);
    }

    public int GenerateID(string name)
    {
        ID = name.ComputeFNV1aHash();
        return ID;
    }

    public int GenerateID()
    {
        ID = _cachedName.ComputeFNV1aHash(); // Uses previously cached name
        return ID;
    }

    public bool Equals(ExampleClass other) => other?.ID == this.ID;

    public override int GetHashCode() => ID.GetHashCode();
}
```

---

### `IUnityComponent`

#### Overview
The **`IUnityComponent`** interface captures GameObject and Transform properties for Unity-specific entities without requiring inheritance from `Component`.

#### Members
- **Properties**:
    - `GameObject gameObject`: Reference to the GameObject containing this component.
    - `Transform transform`: Reference to the Transform of the GameObject.

#### Example Usage
```c#
public class ExampleComponent : MonoBehaviour, IUnityComponent
{
    public GameObject gameObject => base.gameObject;
    public Transform transform => base.transform;
}
```

---

### `IDataProvider<T>`

#### Overview
The **`IDataProvider<T>`** interface provides a contract for supplying data of a specific struct type (`T`). It serves as a mechanism to retrieve immutable or externalized data, ensuring type safety and avoiding direct dependencies on data storage or implementation details.

By constraining `T` to value types (using `struct`), this interface is especially suited for lightweight and efficient data access patterns in systems managing state or shared resources.

#### Members

- **Method**:
  - `void GetData(out T data)`: Retrieves an instance of the data represented by type `T`. The `out` parameter ensures that data is efficiently assigned by reference.

#### Behavior
When implemented, the interface allows objects to serve as a simple data provider. This pattern is useful in scenarios where multiple components or systems need consistent access to the same data.

#### Example Usage
```c#
public struct PlayerStats
{
    public int Health;
    public int Mana;
}

public class PlayerStatsProvider : IDataProvider<PlayerStats>
{
    private readonly PlayerStats _stats = new PlayerStats { Health = 100, Mana = 50 };

    public void GetData(out PlayerStats data)
    {
        data = _stats;
    }
}

// Example retrieval
IDataProvider<PlayerStats> provider = new PlayerStatsProvider();
provider.GetData(out PlayerStats stats);

Console.WriteLine($"Health: {stats.Health}, Mana: {stats.Mana}");
// Output: Health: 100, Mana: 50
```

---

## 2. `PsigenVision.Utilities` Namespace

### Classes:
- **`StringExtensions`**
- **`Bounds1D`**
- **`BoundsInt1D`**
- **`Range1D`**
- **`BoundsCylinderConfig`**
- **`VectorMath`**
- **`VectorExtensions`**

---

### `StringExtensions`

#### Overview
The **`StringExtensions`** class provides utility methods for working with strings, including the efficient computation of hash values.

#### Methods

##### `IsValidMemberName`

###### Overview
The **`IsValidMemberName`** extension method determines if a string conforms to the naming rules of a valid C# member name. This validation includes checks for reserved C# keywords to prevent the name from conflicting with the language syntax.

A valid member name:
- Must begin with a letter or an underscore (`_`).
- Can only include letters, digits, or underscores for subsequent characters.
- Must not match any reserved C# keywords precisely.

###### Pattern Explanation
The method uses a **regular expression** for validation:
```regex
^(?!(?:keyword1|keyword2|...)$)[a-zA-Z_][a-zA-Z0-9_]*$
```

Breakdown:
- `^` anchors the match start, and `$` anchors the end to validate the entire string.
- `(?!(?:reserved_keywords)$)` ensures the name is not a reserved C# keyword.
- `[a-zA-Z_]` validates that the first character is a letter or underscore.
- `[a-zA-Z0-9_]*` allows alphanumeric and underscore characters.

###### Example Usage
```c#
bool result1 = "MyVariable".IsValidMemberName();  // Returns true
bool result2 = "123Variable".IsValidMemberName(); // Returns false (Invalid start character)
bool result3 = "class".IsValidMemberName();       // Returns false (C# reserved keyword)
```

---

##### `IsValidDotSeparatedPath`

###### Overview
The **`IsValidDotSeparatedPath`** extension method verifies whether a string represents a valid dot-separated path. Each segment in the path must conform to the rules of a valid C# member name.

A valid dot-separated path:
- Consists of one or more segments separated by dots (`.`).
- Each segment must:
  - Start with a letter or an underscore (`_`).
  - Only contain letters, digits, or underscores.
  - Not match any reserved C# keywords exactly.

This method is particularly useful for validating namespaces or other hierarchical identifiers.

###### How It Works
The method splits the input string along the dots and checks each segment using the `IsValidMemberName` extension method. The validation fails if:
1. The string is empty or null.
2. Any segment doesn’t conform to C# member naming rules.

###### Example Usage
```c#
bool result1 = "MyNamespace.SubNamespace".IsValidDotSeparatedPath();  // Returns true
bool result2 = "Invalid Namespace".IsValidDotSeparatedPath();         // Returns false (contains spaces)
bool result3 = "123MyNamespace".IsValidDotSeparatedPath();            // Returns false (invalid start in first segment)
bool result4 = "".IsValidDotSeparatedPath();                          // Returns false (empty string)
```

###### Notes
This method is in the `StringExtensions` class, located in the **Common** module of your project.

---

##### `AppendDigitForUniqueName`

###### Overview
The **`AppendDigitForUniqueName`** extension method ensures the uniqueness of a name by appending a numeric suffix if there is a conflict with existing names in a collection.

This method interacts with a `HashSet<string>` of existing names to guarantee uniqueness. If the original name does not already exist, it is returned unchanged. Otherwise, a numeric suffix is added to create a new name.

###### Parameters
- **`originalName`**: The base name to check for uniqueness.
- **`existingNames`**: A reference to a `HashSet<string>` containing names that already exist.
- **`withUnderscore`** *(Optional)*: A boolean flag indicating whether the numeric suffix should be prefixed with an underscore (`_`). Defaults to `false`.
- **`addToHashset`** *(Optional)*: Whether the resulting unique name should be added to the provided `HashSet<string>`. Defaults to `true`.

###### Example Usage
```c#
var existingNames = new HashSet<string> { "Name1", "Name2" };
string uniqueName = "Name".AppendDigitForUniqueName(ref existingNames, withUnderscore: true);

Console.WriteLine(uniqueName);  // Output: "Name_1" if "Name" already exists in the set
```

###### Behavior
1. If `originalName` is unique in `existingNames`, it is returned unchanged.
2. If a conflict is found, a numeric suffix is appended, formatted based on `withUnderscore` (e.g., `Name1` or `Name_1`).
3. The unique name is automatically added to the `HashSet<string>` if `addToHashset` is `true`.

---

##### `EscapeSpecialChars/EscapeSpecial`

###### Overview
The **`EscapeSpecialChars`** method and its corresponding `EscapeSpecial` extension method ensures properly formatted strings for special character handling, escaping special characters in the input string by replacing them with their escaped counterparts. Useful for preparing strings for formats like JSON or other contexts requiring special character handling.

This method/extension currently handles backslashes, double quotes, tabs, new lines, carriage returns, backspaces, and form feed.

###### Parameters
- **`input`**: The input string containing characters to escape.

###### Example Usage
```c#
string rawInput = @"Path: ""C:\Temp""";
string escaped = MyClass.EscapeSpecial(rawInput);

// Result: Path: \"C:\\Temp\"
Debug.Log(escaped); 
```

###### Behavior
- **Sequential Replacement**: The method processes replacements in a specific order. It handles the backslash (\) first to ensure that newly introduced escape characters (like the \ in \") are not accidentally escaped a second time.
- **Literal Transformation**: It converts non-printable control characters (like newlines or tabs) into their equivalent two-character visual representations (e.g., the byte 0x0A becomes the string \n).
- **Null/Empty Safety**: The method includes a guard clause to return string.Empty or null immediately if the input is null, preventing NullReferenceExceptions.
- **Immutability**: Since strings in C# are immutable, each .Replace() call creates a new string instance in memory. For extremely long strings or high-frequency loops, a StringBuilder approach is used internally to maintain performance.
- **No Un-escaping**: This is a one-way transformation. It does not verify if a string is already escaped; it will apply escapes to any matching character regardless of existing context.

---

### `Hasher` Helper Class

#### Overview
The **`Hasher`** static class is the authoritative implementation of the **FNV-1a (Fowler–Noll–Vo)** hash algorithm within PsigenVision Utilities. It provides methods for hashing individual characters and strings, as well as **mixing** pre-existing hash values — making it the foundation for deterministic integer-based ID generation.

All methods are implemented as extension methods. The `seed` parameter on hashing methods defaults to `FNV_OFFSET_BASIS` for standalone use, but can accept a running hash value to **chain** multiple inputs into a single hash.

> See: [FNV Hash Function (Wikipedia)](https://en.wikipedia.org/wiki/Fowler%E2%80%93Noll%E2%80%93Vo_hash_function)

#### Methods

##### `HashFNV1a(char)`
```c#
public static uint HashFNV1a(this char ch, uint seed = Hasher.FNV_OFFSET_BASIS)
```

- **Description**: Computes the FNV-1a hash for a single character. Can be seeded with a running hash to chain multiple characters.
- **Parameters**:
  - `char ch`: The character to hash.
  - `uint seed`: The running hash to continue from, or `FNV_OFFSET_BASIS` to start fresh.
- **Returns**: `uint` — the resulting hash.

---

##### `HashIntFNV1a(char)`
```c#
public static int HashIntFNV1a(this char ch, uint seed = Hasher.FNV_OFFSET_BASIS)
```

- **Description**: Signed `int` wrapper over `HashFNV1a(char)`. Useful when a signed integer result is required (e.g. for use with `IHaveID<T>`).
- **Returns**: `int` — the resulting hash, reinterpreted as a signed integer.

---

##### `HashFNV1a(string)`
```c#
public static uint HashFNV1a(this string str, uint seed = Hasher.FNV_OFFSET_BASIS)
```

- **Description**: Computes the FNV-1a hash for a string by iterating over each character and chaining the result.
- **Parameters**:
  - `string str`: The string to hash.
  - `uint seed`: The initial hash value.
- **Returns**: `uint` — the resulting hash.

---

##### `HashIntFNV1a(string)`
```c#
public static int HashIntFNV1a(this string str, uint seed = Hasher.FNV_OFFSET_BASIS)
```

- **Description**: Signed `int` wrapper over `HashFNV1a(string)`.
- **Returns**: `int` — the resulting hash, reinterpreted as a signed integer.

---

##### `HashMixFNV1a(uint, uint)`
```c#
public static uint HashMixFNV1a(this uint currentHash, uint innerHash)
```

- **Description**:
  Folds an existing hash value into a running hash by processing each of its 4 bytes individually through the FNV-1a algorithm. This is mathematically superior to a simple XOR of the two final values, as it preserves bit distribution across the full output.

- **Parameters**:
  - `uint currentHash`: The running hash to fold into.
  - `uint innerHash`: The hash value to be mixed in.
- **Returns**: `uint` — the combined hash.

---

##### `HashMixFNV1a(uint, int)`
```c#
public static uint HashMixFNV1a(this uint currentHash, int value)
```

- **Description**: Overload of `HashMixFNV1a` that accepts a signed integer (e.g. a raw struct field like `Count` or an enum value). Delegates to the `uint` overload internally.
- **Returns**: `uint` — the combined hash.

---

#### Usage Example
The following demonstrates building a composite deterministic ID from a type name, a nested struct's ID, and a raw integer field:

```c#
public int GetID()
{
    // Start the hash with the type's full name
    uint hash = typeof(MyCommandType).FullName.HashFNV1a();

    // Mix in a nested struct's pre-computed ID
    hash = hash.HashMixFNV1a(Signature.ID);

    // Mix in a raw integer member
    hash = hash.HashMixFNV1a(Priority);

    return unchecked((int)hash);
}
```

#### Notes
- Prefer `HashMixFNV1a` over directly XOR-ing two hash values — processing byte-by-byte yields better distribution and fewer collisions.
- The `seed` parameter enables manual chaining when you need to hash several values in sequence without building an intermediate string.

---

### VectorMath Helper Class

The `PsigenVision.Utilities.VectorMath` class provides utility methods to work with vectors in Unity, offering advanced vector manipulation functionalities.

---

#### **GetAngleOnPlane**

##### Definition:
```csharp
public static float GetAngleOnPlane(Vector3 vector1, Vector3 vector2, Vector3 planeNormal)
```

##### Summary:
Calculates the signed angle in degrees between two vectors relative to the specified plane normal.

##### Parameters:
- `Vector3 vector1`: The first vector used to determine the angle.
- `Vector3 vector2`: The second vector used to determine the angle.
- `Vector3 planeNormal`: The normal vector of the plane on which the angle is calculated.

##### Returns:
- `float`: Returns the signed angle in degrees between the two vectors on the specified plane

---

#### **GetProjectedVector/GetProjectedVectorUnsafe Method**

##### Definition:
```csharp
public static Vector3 GetProjectedVector(Vector3 vector, Vector3 direction)
public static Vector3 GetProjectedVectorUnsafe(Vector3 vector, Vector3 direction) 
```

##### Summary:
Projects a given vector onto a specified direction vector.

##### Parameters:
- `Vector3 vector`: The vector to be projected.
- `Vector3 direction`: The direction vector onto which the projection will occur.

##### Returns:
- `Vector3`: The projected vector in the specified direction.

##### Difference Between Safe and Unsafe
- The passed in `direction` vector must be normalized before using the unsafe method, whereas the safe method normalizes the passed in `direction` vector automatically.

---

#### **RemoveProjection/RemoveProjectionUnsafe Method**

##### Definition:
```csharp
public static Vector3 RemoveProjection(Vector3 vector, Vector3 direction)
public static Vector3 RemoveProjectionUnsafe(Vector3 vector, Vector3 direction)
```

##### Summary:
Removes the component of a vector that is projected onto a specified direction vector.

##### Parameters:
- `Vector3 vector`: The original vector to adjust.
- `Vector3 direction`: The direction vector representing the projection to remove. This vector does not need to be normalized; it will be normalized internally.

##### Returns:
- `Vector3`: A `Vector3` that excludes any contribution of the original vector in the specified direction. This resultant vector is orthogonal to the direction.

##### Difference Between Safe and Unsafe
- The passed in `direction` vector must be normalized before using the unsafe method, whereas the safe method normalizes the passed in `direction` vector automatically.

---

##### Example:
```csharp
using UnityEngine;
using PsigenVision.Utilities;

public class Example : MonoBehaviour
{
    void Start()
    {
        Vector3 movementVelocity = new Vector3(12, 0, 5);
        Vector3 momentumDirection = new Vector3(0, 0, 1); // Horizontal momentum along the Z-axis

        // Remove the contribution of horizontal momentum
        Vector3 adjusted = VectorMath.RemoveProjection(movementVelocity, momentumDirection);

        Debug.Log($"Resultant Vector: {adjusted}"); // Logs the velocity orthogonal to the momentum direction
    }
}
```

##### Remarks:
- Use this method to cleanly isolate portions of movement or velocity orthogonal to a given direction.
- Common applications include removing horizontal momentum from character movement in games.

---

#### **GetProjectedMagnitude/GetProjectedMagnitudeUnsafe Method**

##### Definition:
```csharp
public static float GetProjectedMagnitude(Vector3 vector, Vector3 direction)
public static float GetProjectedMagnitudeUnsafe(Vector3 vector, Vector3 direction)
```

##### Summary:
Calculates the signed scalar magnitude (scalar projection) of a given vector onto a specified direction vector.

##### Parameters:
- `Vector3 vector`: The vector to be projected.
- `Vector3 direction`: The direction vector onto which the projection will occur. This vector does not need to be normalized; it is normalized internally.

##### Returns:
- `float`: The signed scalar projection of the `vector` onto the `direction`.
	- **Positive Value**: Indicates alignment with the `direction`.
	- **Negative Value**: Indicates opposition to the `direction`.

##### Difference Between Safe and Unsafe
- The passed in `direction` vector must be normalized before using the unsafe method, whereas the safe method normalizes the passed in `direction` vector automatically.

---

#### **Map2DTo3D Method**

##### Definition:
```csharp
public static Vector3 Map2DTo3D(Vector2 vector2, Vector3 xAxis3D, Vector3 yAxis3D)
```

##### Summary:
Maps a 2D vector into a 3D vector by projecting it along two custom 3D axis directions (`xAxis3D` and `yAxis3D`).

##### Parameters:
- `Vector2 vector2`: The 2D vector to map into 3D space.
- `Vector3 xAxis3D`: The 3D vector representing the X-axis direction in the target 3D space.
- `Vector3 yAxis3D`: The 3D vector representing the Y-axis direction in the target 3D space.

##### Returns:
- `Vector3`: The resulting 3D vector, aligned to the specified axes.

##### Example:
```csharp
using UnityEngine;
using PsigenVision.Utilities;

public class Example : MonoBehaviour
{
    void Start()
    {
        Vector2 input = new Vector2(2, 5);
        Vector3 xAxis3D = Vector3.right;  // X-axis in 3D
        Vector3 yAxis3D = Vector3.up;     // Y-axis in 3D

        Vector3 result = VectorMath.Map2DTo3D(input, xAxis3D, yAxis3D);

        Debug.Log($"Mapped Vector: {result}");
    }
}
```

---

#### **Project2DToPlane Method**

##### Definition:
```csharp
public static Vector3 Project2DToPlane(Vector2 vector2, Vector3 xAxis3D, Vector3 yAxis3D, Vector3 planeNormal)
```

##### Summary:
Projects a 2D vector onto a 3D plane defined by specified 2D axis orientations (`xAxis2D` and `yAxis2D`) and the plane's normal vector (`planeNormal`).

##### Parameters:
- `Vector2 vector2`: The 2D vector to project onto the plane.
- `Vector2 xAxis2D`: The 3D x-axis direction defining the alignment of the plane in 3D.
- `Vector2 yAxis2D`: The 3D y-axis direction defining the alignment of the plane in 3D.
- `Vector3 planeNormal`: The normal vector of the target plane.

##### Returns:
- `Vector3`: The resulting 3D vector after projecting the 2D vector onto the specified 3D plane.

##### Remarks:
Before projection, the method normalizes the corresponding 3D vectors derived from the 2D axis directions.

##### Example:
```csharp
using UnityEngine;
using PsigenVision.Utilities;

public class Example : MonoBehaviour
{
    void Start()
    {
        Vector2 input = new Vector2(3, -1);
        Vector2 xAxis3D = new Vector3(1, 0, 0); // X direction (2D)
        Vector2 yAxis3D = new Vector2(0, 1, 0); // Y direction (3D)
        Vector3 planeNormal = Vector3.forward; // Normal vector of the target plane

        Vector3 projectedResult = VectorMath.Project2DToPlane(input, xAxis3D, yAxis3D, planeNormal);

        Debug.Log($"Projected Vector: {projectedResult}");
    }
}
```

---

#### Examples

##### Using GetProjectedVector:
```csharp
using UnityEngine;
using PsigenVision.Utilities;

public class Example : MonoBehaviour
{
    void Start()
    {
        Vector3 velocity = new Vector3(10, 5, 0);
        Vector3 direction = new Vector3(1, 0, 0); // Project onto the X-Axis

        Vector3 projected = VectorMath.GetProjectedVector(velocity, direction);

        Debug.Log($"Projected Vector: {projected}");
    }
}
```

##### Using GetProjectedMagnitude:
```csharp
using UnityEngine;
using PsigenVision.Utilities;

public class Example : MonoBehaviour
{
    void Start()
    {
        Vector3 force = new Vector3(5, -10, 0);
        Vector3 upwardDirection = new Vector3(0, 1, 0); // Upward direction (Y-Axis)

        float projectedMagnitude = VectorMath.GetProjectedMagnitude(force, upwardDirection);

        if (projectedMagnitude < 0)
        {
            Debug.Log("The force has a downward component (opposed to the upward direction).");
        }
        else
        {
            Debug.Log($"The upward component of the force is: {projectedMagnitude}");
        }
    }
}
```

##### Using Map2DTo3D:
```csharp
using UnityEngine;
using PsigenVision.Utilities;

public class Example : MonoBehaviour
{
    void Start()
    {
        Vector2 input = new Vector2(-1, 4);
        Vector3 xDirection = Vector3.right;
        Vector3 yDirection = Vector3.up;

        Vector3 mapped = VectorMath.Map2DTo3D(input, xDirection, yDirection);

        Debug.Log($"Mapped 3D Vector: {mapped}");
    }
}
```

##### Using Project2DToPlane:
```csharp
using UnityEngine;
using PsigenVision.Utilities;

public class Example : MonoBehaviour
{
    void Start()
    {
        Vector2 input = new Vector2(1, -2);
        Vector2 xAxis3D = new Vector3(1, 0, 0);
        Vector2 yAxis3D = new Vector3(0, 1, 0);
        Vector3 planeNormal = Vector3.up;

        Vector3 planeProjection = VectorMath.Project2DToPlane(input, xAxis3D, yAxis3D, planeNormal);

        Debug.Log($"Projected Vector3 onto Plane: {planeProjection}");
    }
}
```
---

##### **Project/ProjectUnsafe (High-Performance Variant)**

##### Definition:
```csharp
public static void Project(ref Vector3 vector, Vector3 direction)
public static void ProjectUnsafe(ref Vector3 vector, Vector3 direction)
```

##### Summary:
Projects a vector onto a specified direction by modifying the original vector in-place to reduce memory allocations in performance-critical situations.

##### Parameters:
- `ref Vector3 vector`: The original vector to be projected. This vector is modified directly.
- `Vector3 direction`: The direction vector representing the projection target. This vector will be normalized internally.

##### Returns:
None (the modification is done in-place).

##### Difference Between Safe and Unsafe
- The passed in `direction` vector must be normalized before using the unsafe method, whereas the safe method normalizes the passed in `direction` vector automatically.

##### Example:
```csharp
using UnityEngine;
using PsigenVision.Utilities;

public class Example : MonoBehaviour
{
    void Start()
    {
        Vector3 velocity = new Vector3(10, 5, 0);
        Vector3 direction = Vector3.right;

        VectorMath.Project(ref velocity, direction);

        Debug.Log($"Projected Velocity (in-place): {velocity}");
    }
}
```

##### Remarks:
This method is designed for scenarios where performance is critical, such as during physics updates or tight game loops.

---

##### **RemoveProjection/RemoveProjectionUnsafe (High-Performance Variant)**

##### Definition:
```csharp
public static void RemoveProjection(ref Vector3 vector, Vector3 direction)
public static void RemoveProjectionUnsafe(ref Vector3 vector, Vector3 direction)
```

##### Summary:
Removes the component of a vector aligned to a direction, modifying the original vector in-place for performance-critical use.

##### Parameters:
- `ref Vector3 vector`: The original vector to adjust. This vector is modified directly.
- `Vector3 direction`: The direction vector representing the projection to remove. This vector will be normalized internally.

##### Returns:
None (the modification is done in-place).

##### Difference Between Safe and Unsafe
- The passed in `direction` vector must be normalized before using the unsafe method, whereas the safe method normalizes the passed in `direction` vector automatically.

##### Example:
```csharp
using UnityEngine;
using PsigenVision.Utilities;

public class Example : MonoBehaviour
{
    void Start()
    {
        Vector3 velocity = new Vector3(10, 5, 0);
        Vector3 direction = Vector3.right;

        VectorMath.RemoveProjection(ref velocity, direction);

        Debug.Log($"Vector after removing projection (in-place): {velocity}");
    }
}
```

##### Remarks:
This method is optimized for removing unwanted components during frequent calculations in performance-critical code.

---

#### **ChangeMagnitude**

##### Definition:
```csharp
public static Vector3 ChangeMagnitude(Vector3 vector3, float magnitude)
```

##### Summary:
Changes the magnitude of the given vector to the specified value while maintaining its direction.

##### Parameters:
- `Vector3 vector3`: The vector whose magnitude is to be changed. The direction of this vector remains unchanged.
- `float magnitude`: The new magnitude to assign to the vector.

##### Returns:
- `Vector3`: A new vector with the specified magnitude and the same direction as the input vector.

##### Example:
```csharp
using UnityEngine;

public class Example : MonoBehaviour
{
    void Start()
    {
        Vector3 original = new Vector3(1, -1, 2);
        Vector3 result = VectorMath.ChangeMagnitude(original, 5f);

        Debug.Log($"Changed Magnitude: {result}");
    }
}
```

---

#### **ChangeMagnitude (ref Vector3)**

##### Definition:
```csharp
public static void ChangeMagnitude(ref Vector3 vector3, float magnitude)
```

##### Summary:
Changes the magnitude of the given vector to the specified value while maintaining its direction. This method modifies the original vector in-place.

##### Parameters:
- `ref Vector3 vector3`: The vector whose magnitude is to be updated. This vector is modified in-place.
- `float magnitude`: The new magnitude to assign to the vector.

##### Returns:
- `(void)`: No return value. The target vector is modified in-place.

##### Example:
```csharp
using UnityEngine;

public class Example : MonoBehaviour
{
    void Start()
    {
        Vector3 vector = new Vector3(2, 3, 6);
        VectorMath.ChangeMagnitude(ref vector, 10f);

        Debug.Log($"Modified Vector: {vector}");
    }
}
```

---

#### Use Cases

##### GetProjectedVector
- Determine how much of a vector lies in a particular direction.
- Useful in aligning objects, force vectors, or movement directions.

##### GetProjectedMagnitude
- Analyze the relative direction of forces or movement (e.g., detecting upward or downward components).
- Detect opposing forces or misalignments in momentum.

##### Map2DTo3D
- Transform 2D vectors into 3D space using custom axis mappings.
- Use for motion systems that require translating 2D input into a 3D environment.

##### Project2DToPlane
- Project 2D data onto a 3D surface while aligning with custom axes.
- Useful in rendering, procedural generation, or handling 2D UI transforms on a 3D plane.

##### Notes on Usage
- **`VectorExtensions`** methods are user-friendly and return a new `Vector3`. They are suitable when readability and flexibility are more important than performance.
- **`VectorMath`** methods (`ref` versions) are designed for high-performance applications where frequent vector operations in tight loops (e.g., physics systems) demand minimal memory allocation.

---

#### **MoveMeTowards**

##### Definition:
```csharp
public static void MoveMeTowards(ref Vector3 me, Vector3 towards, float maxDistanceDelta)
```

##### Summary:
Moves a vector towards a specified target position in-place by a maximum distance delta.

##### Parameters:
- `ref Vector3 me`: The current vector position to be moved. This vector is modified in-place.
- `Vector3 towards`: The target vector position to move towards.
- `float maxDistanceDelta`: The maximum distance the vector can move in this step.

##### Returns:
- `(void)`: No return value. The target vector is modified in-place.

##### Example:
```csharp
using UnityEngine;

public class Example : MonoBehaviour
{
    void Start()
    {
        Vector3 currentPos = new Vector3(0, 0, 0);
        Vector3 targetPos = new Vector3(10, 0, 0);

        VectorMath.MoveMeTowards(ref currentPos, targetPos, 2f);

        Debug.Log($"New Position: {currentPos}");
    }
}
```
---

#### **MoveTowardsZero**

##### Definition:
```csharp
public static void MoveTowardsZero(ref Vector3 vector, float maxDistanceDelta)
```

##### Summary:
Gradually moves a vector toward the origin (zero) in-place by a maximum distance delta.

##### Parameters:
- `ref Vector3 vector`: The vector to be moved. This is modified in-place.
- `float maxDistanceDelta`: The maximum distance the vector can move toward zero in this operation.

##### Returns:
- `(void)`: No return value. The vector is updated in-place.

##### Example:
```csharp
using UnityEngine;

public class Example : MonoBehaviour
{
    void Start()
    {
        Vector3 vector = new Vector3(12, -8, 5);

        VectorMath.MoveTowardsZero(ref vector, 4f);

        Debug.Log($"Updated Vector: {vector}");
        // Logs the new vector position closer to zero but within the delta.
    }
}
```

---

##### Definition:
```csharp
public static Vector3 MoveTowardsZero(Vector3 vector, float maxDistanceDelta)
```

##### Summary:
Gradually moves a vector toward the origin (zero) by a specified maximum distance delta, returning the updated vector.

##### Parameters:
- `Vector3 vector`: The vector to be moved toward zero.
- `float maxDistanceDelta`: The maximum distance the vector can move toward zero in this operation.

##### Returns:
- `Vector3`: The updated vector after moving toward zero by the specified distance delta.

##### Example:
```csharp
using UnityEngine;

public class Example : MonoBehaviour
{
    void Start()
    {
        Vector3 result = VectorMath.MoveTowardsZero(new Vector3(7, 3, -2), 2f);

        Debug.Log($"Moved Vector: {result}");
        // Logs the updated vector closer to zero by up to a delta of 2f.
    }
}
```
---
Happy coding with `VectorMath`!

---

### **VectorExtensions Class**

---

#### **Project/ProjectUnsafe (Extension Method)**

##### Definition:
```csharp
public static Vector3 Project(this Vector3 vector, Vector3 direction)
public static Vector3 ProjectUnsafe(this Vector3 vector, Vector3 direction)
```

##### Summary:
Projects a vector onto a specified direction vector, returning the resulting projection as a new `Vector3`.

##### Parameters:
- `Vector3 vector`: The original `Vector3` to project.
- `Vector3 direction`: The direction vector representing where the projection will occur.

##### Returns:
- `Vector3`: A new vector representing the projection of the original vector onto the specified direction.

##### Difference Between Safe and Unsafe
- The passed in `direction` vector must be normalized before using the unsafe method, whereas the safe method normalizes the passed in `direction` vector automatically.

##### Example:
```csharp
using UnityEngine;
using PsigenVision.Utilities;

public class Example : MonoBehaviour
{
    void Start()
    {
        Vector3 velocity = new Vector3(10, 5, 0);
        Vector3 direction = Vector3.right;

        Vector3 projected = velocity.Project(direction);

        Debug.Log($"Projected Velocity: {projected}");
    }
}
```

---

#### **RemoveProjection/RemoveProjectionUnsafe (Extension Method)**

##### Definition:
```csharp
public static Vector3 RemoveProjection(this Vector3 vector, Vector3 direction)
public static Vector3 RemoveProjectionUnsafe(this Vector3 vector, Vector3 direction)
```

##### Summary:
Removes the component of a vector projected onto a direction, returning a new vector that is orthogonal to the direction.

##### Parameters:
- `Vector3 vector`: The original vector to adjust.
- `Vector3 direction`: The direction vector onto which the projection is performed.

##### Returns:
- `Vector3`: A new vector representing the original vector with its projected component removed.

##### Difference Between Safe and Unsafe
- The passed in `direction` vector must be normalized before using the unsafe method, whereas the safe method normalizes the passed in `direction` vector automatically.

##### Example:
```csharp
using UnityEngine;
using PsigenVision.Utilities;

public class Example : MonoBehaviour
{
    void Start()
    {
        Vector3 velocity = new Vector3(10, 5, 0);
        Vector3 direction = Vector3.right;

        Vector3 adjusted = velocity.RemoveProjection(direction);

        Debug.Log($"Adjusted Velocity: {adjusted}");
    }
}
```

---

#### **ProjectMagnitude/ProjectMagnitudeUnsafe (Extension Method)**

##### Definition:
```csharp
public static float ProjectMagnitude(this Vector3 vector, Vector3 direction)
public static float ProjectMagnitudeUnsafe(this Vector3 vector, Vector3 direction)
```

##### Summary:
Calculates the signed scalar magnitude (scalar projection) of a given vector onto a specified direction vector.

##### Parameters:
- `Vector3 vector`: The original vector.
- `Vector3 direction`: The direction vector onto which the scalar projection is performed.

##### Returns:
- `float`: The signed scalar magnitude of the projected vector.

##### Difference Between Safe and Unsafe
- The passed in `direction` vector must be normalized before using the unsafe method, whereas the safe method normalizes the passed in `direction` vector automatically.

##### Example:
```csharp
using UnityEngine;
using PsigenVision.Utilities;

public class Example : MonoBehaviour
{
    void Start()
    {
        Vector3 force = new Vector3(10, 5, 0);
        Vector3 direction = Vector3.up;

        float projectedMagnitude = force.ProjectMagnitude(direction);

        Debug.Log($"Projected Magnitude: {projectedMagnitude}");
    }
}
```

---

#### **MapTo3D (Extension Method)**

##### Definition:
```csharp
public static Vector3 MapTo3D(this Vector2 vector2, Vector3 xAxis3D, Vector3 yAxis3D)
```

##### Summary:
Maps a 2D vector to a 3D space using specified 3D axes. The `Vector2` is translated into a `Vector3` with user-defined directions.

##### Parameters:
- `Vector2 vector2`: The original vector in 2D space.
- `Vector3 xAxis3D`: The 3D axis representing the X-axis in the 2D plane.
- `Vector3 yAxis3D`: The 3D axis representing the Y-axis in the 2D plane.

##### Returns:
- `Vector3`: A new vector in 3D space.

##### Example:
```csharp
using UnityEngine;
using PsigenVision.Utilities;

public class Example : MonoBehaviour
{
    void Start()
    {
        Vector2 input2D = new Vector2(1, 3);
        Vector3 mapped = input2D.MapTo3D(Vector3.right, Vector3.up);

        Debug.Log($"Mapped Vector: {mapped}");
    }
}
```

---

#### **ProjectToPlane (Extension Method)**

##### Definition:
```csharp
public static Vector3 ProjectToPlane(this Vector2 vector2, Vector3 normal3D, Vector3 xAxis3D, Vector3 yAxis3D)
```

##### Summary:
Projects a 2D vector onto a 3D plane defined by the given plane's normal vector and user-defined 3D axes. The result is a `Vector3` projection.

##### Parameters:
- `Vector2 vector2`: The original vector in 2D space.
- `Vector3 normal3D`: The normal vector of the plane for projection.
- `Vector3 xAxis3D`: The 3D axis representing the X-axis in the 2D plane.
- `Vector3 yAxis3D`: The 3D axis representing the Y-axis in the 2D plane.

##### Returns:
- `Vector3`: A new vector projected onto the 3D plane.

##### Example:
```csharp
using UnityEngine;
using PsigenVision.Utilities;

public class Example : MonoBehaviour
{
    void Start()
    {
        Vector2 vec2 = new Vector2(4, 2);
        Vector3 projectedOnPlane = vec2.ProjectToPlane(Vector3.forward, Vector3.right, Vector3.up);

        Debug.Log($"Projected on Plane: {projectedOnPlane}");
    }
}
```

---

### **VectorExtensions.ChangeMagnitude (Extension Method)**

#### Definition:
```csharp
public static Vector3 ChangeMagnitude(this Vector3 vector3, float magnitude)
```

#### Summary:
An extension method that changes the magnitude of the given vector to the specified value while maintaining its direction.

#### Parameters:
- `Vector3 vector3`: The vector whose magnitude is to be changed. The direction of this vector remains unchanged.
- `float magnitude`: The new magnitude to assign to the vector.

#### Returns:
- `Vector3`: A new vector with the specified magnitude and the same direction as the input vector.

#### Example:
```csharp
using UnityEngine;

public class Example : MonoBehaviour
{
    void Start()
    {
        Vector3 original = new Vector3(3, 4, 5);
        Vector3 result = original.ChangeMagnitude(8f);

        Debug.Log($"Changed Magnitude (Extension): {result}");
    }
}
```
---

### **MoveMeTowards (Extension Method)**

#### Definition:
```csharp
public static Vector3 MoveMeTowards(this Vector3 me, Vector3 towards, float maxDistanceDelta)
```

#### Summary:
Moves a vector towards a specified target position by a maximum distance delta.

#### Parameters:
- `Vector3 me`: The current vector position to be moved.
- `Vector3 towards`: The target vector position to move towards.
- `float maxDistanceDelta`: The maximum distance the vector can move in this step.

#### Returns:
- `Vector3`: A new vector position after moving towards the target position.

#### Example:
```csharp
using UnityEngine;

public class Example : MonoBehaviour
{
    void Start()
    {
        Vector3 currentPos = new Vector3(0, 0, 0);
        Vector3 targetPos = new Vector3(10, 0, 0);

        Vector3 result = currentPos.MoveMeTowards(targetPos, 2f);
        Debug.Log($"New Position: {result}");
    }
}
```

---

### **MoveTowardsZero (Extension Method)**

#### Definition:
```csharp
public static Vector3 MoveTowardsZero(this Vector3 vector, float maxDistanceDelta)
```

#### Summary:
Gradually moves a vector closer to the origin (zero) by a maximum distance delta, returning the updated vector.

#### Parameters:
- `Vector3 vector`: The starting vector to move toward the origin.
- `float maxDistanceDelta`: The maximum distance the vector can move toward the origin.

#### Returns:
- `Vector3`: The updated vector position after moving closer to zero.

#### Example:
```csharp
using UnityEngine;

public class Example : MonoBehaviour
{
    void Start()
    {
        Vector3 current = new Vector3(-10, 15, 7);

        Vector3 result = current.MoveTowardsZero(5f);

        Debug.Log($"New Vector: {result}");
        // Logs the vector after moving 5f closer to zero.
    }
}
```
---

### `CommandSO<On, With>`

#### Overview
The **`CommandSO<On, With>`** class is a generalized implementation of the Flyweight Command Pattern. It allows defining stateless, reusable logic encapsulated in a `ScriptableObject` for execution on a target object (`On`) with some data (`With`).

#### Members
- **Methods**:
  - `abstract void Execute(On obj, With data)`: Executes the command with the specified target object and data.

#### Example Usage

- **Specialized Command**:
  ```csharp
  [CreateAssetMenu(menuName = "Commands/TransformCommand")]
  public class TransformCommand : CommandSO<Transform, Vector3>
  {
      public override void Execute(Transform target, Vector3 data)
      {
          target.position = data;
      }
  }
  ```

- **Executing a Command**:
  ```csharp
  TransformCommand moveCommand = ...;
  moveCommand.Execute(playerTransform, new Vector3(5, 5, 5));
  ```

---

### `Bounds1D`

#### Overview
**`Bounds1D`** is a serializable struct representing a one-dimensional float range defined by a `lower` and `upper` bound. It supports random sampling within the range, boundary checking, and an optional `fixAtUpperBound` flag that makes `Next()` always return the upper value rather than a random one.

The `negateLowerBound` parameter, available on most methods, negates the stored `lower` value before use — allowing symmetric ranges like `[-x, x]` to be configured from a single positive `lower` field in the Inspector.

#### Members
- **Methods**:
    - `float Lower(bool negateLowerBound = false)`: Returns the lower bound, optionally negated.
    - `float Upper`: Returns the upper bound.
    - `float Next(bool negateLowerBound = false)`: Returns a random value in `[Lower, Upper]`, or `Upper` if `fixAtUpperBound` is set.
    - `float Size(bool negateLowerBound = false)`: Returns `Upper - Lower`.
    - `bool PassedLower(float value, bool negateLowerBound = false)`: Returns `true` if `value < Lower`.
    - `bool PassedUpper(float value)`: Returns `true` if `value > Upper`.
    - `bool OutOfBounds(float value, bool negateLowerBound = false)`: Returns `true` if `value` is outside `[Lower, Upper]`.
- **Constructor**:
    - `Bounds1D(float lowerBound, float upperBound, bool fixAtUpperBound)`

#### Example Usage
```c#
[SerializeField] Bounds1D spawnHeight = new Bounds1D(0.5f, 3f, false);

void SpawnObject()
{
    float y = spawnHeight.Next();
    Instantiate(prefab, new Vector3(0, y, 0), Quaternion.identity);
}

// Symmetric range: lower = 1f treated as [-1, 1] using negateLowerBound
[SerializeField] Bounds1D swayRange = new Bounds1D(1f, 1f, false);

float GetSway() => swayRange.Next(negateLowerBound: true);
```

#### Notes
- When `fixAtUpperBound` is `true`, `Next()` always returns `upper` regardless of `lower`. Useful for deterministic "max" configurations you may want to randomize later by unchecking the flag.
- `negateLowerBound` negates the stored `lower` field value itself — it does not negate the return value. `Bounds1D(1f, 5f, false).Next(negateLowerBound: true)` samples from `[-1, 5]`, not `[-5, -1]`.

---

### `BoundsInt1D`

#### Overview
**`BoundsInt1D`** is the integer equivalent of `Bounds1D`. It supports random integer sampling, boundary checking, and the same `fixAtUpperBound` and `negateLowerBound` mechanics.

> **Important:** `Next()` calls `Random.Range(lower, upper + 1)` because Unity's `Random.Range(int, int)` overload is exclusive on the upper bound. The `+1` ensures `upper` is included in the possible results.

#### Members
- **Methods**:
    - `int Next(bool negateLowerBound = false)`: Returns a random integer in `[Lower, Upper]` (inclusive), or `Upper` if `fixAtUpperBound` is set.
    - `int Size(bool negateLowerBound = false)`: Returns `Upper - Lower`.
    - `bool PassedLower(float value, bool negateLowerBound = false)`: Returns `true` if `value < Lower`.
    - `bool PassedUpper(float value)`: Returns `true` if `value > Upper`.
    - `bool OutOfBounds(float value, bool negateLowerBound = false)`: Returns `true` if `value` is outside `[Lower, Upper]`.
- **Constructor**:
    - `BoundsInt1D(int lowerBound, int upperBound, bool fixAtUpperBound)`

#### Example Usage
```c#
[SerializeField] BoundsInt1D dropCount = new BoundsInt1D(1, 5, false);

void OnEnemyDeath()
{
    int count = dropCount.Next();
    for (int i = 0; i < count; i++)
        SpawnDrop();
}
```

---

### `Range1D`

#### Overview
**`Range1D`** is a simplified serializable float range with `From` and `To` values. Unlike `Bounds1D`, it has no random sampling, no `fixAtUpperBound` toggle, and uses `From`/`To` naming. It is intended for use as a threshold or boundary check range where random sampling is not needed.

#### Members
- **Properties**:
    - `float From`: The lower bound.
    - `float To`: The upper bound.
- **Methods**:
    - `float Size(bool negateLowerBound = false)`: Returns `To - From` (or `To + From` if `negateLowerBound` is true).
    - `bool PassedLower(float value, bool negateLowerBound = false)`: Returns `true` if `value < From`.
    - `bool PassedUpper(float value)`: Returns `true` if `value > To`.
    - `bool OutOfBounds(float value, bool negateLowerBound = false)`: Returns `true` if `value` falls outside `[From, To]`.
- **Constructor**:
    - `Range1D(float fromBound, float toBound)`

#### Example Usage
```c#
[SerializeField] Range1D validSpeed = new Range1D(0.5f, 10f);

void Update()
{
    if (validSpeed.OutOfBounds(rigidbody.velocity.magnitude))
        Debug.LogWarning("Speed out of valid range.");
}
```

#### Notes
- Use `Bounds1D` when you need random sampling; use `Range1D` when you only need boundary or threshold checks.

---

### `BoundsCylinderConfig`

#### Overview
**`BoundsCylinderConfig`** is a serializable struct that defines a cylindrical volume in world space. It is used to randomly sample positions within a cylinder, making it useful for area spawners, scatter zones, or ability area definitions.

#### Members
- **Properties**:
    - `Vector3 Center`: The center of the cylinder's base in world space.
    - `float Radius`: The XZ-plane radius of the cylinder.
    - `Bounds1D Height`: A `Bounds1D` defining the vertical extent of the cylinder.
- **Methods**:
    - `Vector3 Next(bool negateLowerBound)`: Returns a random point inside the cylinder. XZ position is sampled from `Random.insideUnitCircle * Radius`; Y position is sampled from `Height.Next(negateLowerBound)`.
- **Constructor**:
    - `BoundsCylinderConfig(Vector3 center, float radius, Bounds1D height)`

#### Example Usage
```c#
[SerializeField] BoundsCylinderConfig spawnZone;

void SpawnEnemy()
{
    Vector3 spawnPos = spawnZone.Next(negateLowerBound: false);
    Instantiate(enemyPrefab, spawnPos, Quaternion.identity);
}
```

#### Notes
- Pass `negateLowerBound: true` to `Next()` for symmetric height ranges (e.g. a cylinder that spans both above and below `Center`).
- The XZ sampling uses `Random.insideUnitCircle`, which distributes uniformly across the disk area, not just the perimeter.

---

## 3. `PsigenVision.Utilities.Collection` Namespace

### Classes:
- **`SortedListExtensions`**

---

### `SortedListExtensions`

#### Overview
The **`SortedListExtensions`** class provides helper methods to simplify operations on **SortedList<TKey, List<TValue>>** structures. These enhancements enable quicker manipulation and management of complex collections.

#### Methods

##### 1. `Remove<TKey, TValue>`
```c#
public static void Remove<TKey, TValue>(this SortedList<TKey, List<TValue>> list, TKey key, TValue value)
```

- **Description**:
  Removes a value from the list of values for a specific key in a SortedList. This does **not** remove the key if the list becomes empty.

- **Usage**:
  ```c#
  sortedList.Remove("Category1", "ValueA");
  ```

---

##### 2. `ThoroughRemove<TKey, TValue>`
```c#
public static void ThoroughRemove<TKey, TValue>(this SortedList<TKey, List<TValue>> list, TKey key, TValue value)
```

- **Description**:
  Removes a value from the list of values for a specific key and additionally removes the key if its list becomes empty.

- **Usage**:
  ```c#
  sortedList.ThoroughRemove("Category1", "ValueA");
  ```

---

##### 3. `TryRemove<TKey, TValue>`
```c#
public static bool TryRemove<TKey, TValue>(this SortedList<TKey, List<TValue>> list, TKey key, TValue value)
```

- **Description**:
  Attempts to remove a value from the list linked to the given key. Returns a boolean indicating success or failure.

---

##### 4. `TryThoroughRemove<TKey, TValue>`
```c#
public static bool TryThoroughRemove<TKey, TValue>(this SortedList<TKey, List<TValue>> list, TKey key, TValue value)
```

- **Description**:
  Similar to `TryRemove`, but also removes the key from the collection if the list becomes empty.

- **Usage**:
  ```c#
  bool success = sortedList.TryThoroughRemove("Category1", "ValueA");
  ```

---

### Refactoring Notes for `SortedListExtensions`

- **Null Safety**:
  Ensure the integrity of the `SortedList` methods by adding null-checks to prevent exceptions or undefined behaviors.

- **Generic Improvements**:
  Extend support for additional data structures, integrating with `SortedDictionary` or similar collections.

---

### `StandardCollectionExtensions`

#### Overview
The **`StandardCollectionExtensions`** static class provides utility methods to manipulate and extend standard collections in a more efficient and expressive manner. These methods are designed to enhance existing .NET collections with additional functionality, simplifying common coding tasks and improving readability.

#### Methods

##### 1. `LengthenBy`

###### Overview
The **`LengthenBy`** method creates a new array that is larger than the original by a specified number of elements and optionally shifts the original array's contents. It is useful for dynamically resizing arrays while ensuring the existing data is preserved.

###### Parameters
- **`array`**: The source array to be lengthened.
- **`by`**: The number of additional elements to add to the new array. Must be greater than zero.
- **`reversed`** *(Optional)*: Specifies whether the original array's contents should be positioned at the end of the resized array instead of the beginning. Defaults to `false`.

###### Behavior
1. Creates a new array with a size equal to the original array size plus the value of `by`.
2. Copies the original contents into the new array, either at the start or the end based on the `reversed` flag.
3. Leaves the newly added elements uninitialized (for value types, defaults to `default(T)`).

###### Example Usage
```c#
int[] numbers = { 1, 2, 3 };
int[] expanded = numbers.LengthenBy(2, reversed: false);
// expanded = { 1, 2, 3, 0, 0 }

int[] reversedExpanded = numbers.LengthenBy(2, reversed: true);
// reversedExpanded = { 0, 0, 1, 2, 3 }
```

###### Exceptions
- **`ArgumentOutOfRangeException`**: Thrown when `by` is less than or equal to zero.

---

## Final Notes

This modular breakdown organizes the **Common Utilities** by namespace, focusing on their respective scopes:
1. **`PsigenVision`**: Interfaces and core abstractions.
2. **`PsigenVision.Utilities`**: Common utilities to streamline development.
3. **`PsigenVision.Utilities.Collection`**: Specialized collection operations.


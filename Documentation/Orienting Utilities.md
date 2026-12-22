# Orienting Utilities

The **Orienting Utilities** module provides tools for working with orientations, poses, rotations, and curve-driven lerp motion. It is the home of both low-level quaternion helpers and higher-level lerp configuration structs used to drive smooth animated transitions.

This module also contains **`VectorMath`** and **`VectorExtensions`** (moved from Core Utilities). Their documentation can currently be found in [Common Utilities](Common%20Utilities.md) under section `2. PsigenVision.Utilities Namespace`.

---

## 1. `PsigenVision.Utilities` Namespace

### Classes/Structs:
- **`EulerPose`** *(struct)*
- **`LerpConfig`** *(struct)*
- **`ScaledLerpConfig`** *(struct)*
- **`QuaternionHelper`** *(static class)*
- **`VectorMath`** — see [Common Utilities](Common%20Utilities.md)
- **`VectorExtensions`** — see [Common Utilities](Common%20Utilities.md)

---

### `EulerPose`

#### Overview
**`EulerPose`** is a serializable struct that stores a world-space pose (position and orientation) using Euler angles for the rotation component. It is Unity-Inspector-friendly and supports conversion to Unity's built-in `Pose` type.

#### Members
- **Fields** *(serialized)*:
    - `Vector3 position`: The world-space position.
    - `Vector3 rotation`: The orientation stored as Euler angles in degrees.
- **Methods**:
    - `Pose ToPose()`: Converts the `EulerPose` to a Unity `Pose` by constructing a `Quaternion` from the stored Euler angles via `Quaternion.Euler(rotation)`.
- **Constructors**:
    - `EulerPose(Vector3 position, Vector3 rotation)`: Explicit construction from position and Euler angles.
    - `EulerPose(Transform transform)`: Captures the current world-space position and rotation of a Transform.
    - `EulerPose(Component component)`: Captures the world-space position and rotation from any Component's Transform.

#### Example Usage
```c#
// Snapshot a transform's current pose
EulerPose savedPose = new EulerPose(transform);

// Restore it later
Pose pose = savedPose.ToPose();
transform.SetPositionAndRotation(pose.position, pose.rotation);

// Or define an offset pose in the Inspector and use it at spawn time
[SerializeField] EulerPose spawnPose;

void Spawn()
{
    Pose p = spawnPose.ToPose();
    Instantiate(prefab, p.position, p.rotation);
}
```

#### Notes
- The rotation field stores Euler angles as returned by `Transform.rotation.eulerAngles` — values are in the range `[0, 360)`. Be aware of gimbal lock behavior near ±90° on the X axis.
- Calling `ToPose()` twice creates two separate `Pose` values but does not allocate; `Pose` is a struct.

---

### `LerpConfig`

#### Overview
**`LerpConfig`** is a serializable struct that encapsulates all parameters needed to drive a curve-shaped lerp animation in a frame-rate independent way. It supports two rate modes — **Duration** (time-based) and **Speed** (distance-based) — and optionally adds a randomized delay before the animation begins.

Progress is accumulated each frame and evaluated through an `AnimationCurve`, making it easy to shape the interpolation profile (ease-in, ease-out, bounce, etc.) entirely from the Inspector.

#### Members
- **Methods**:
    - `float EvaluatedFixedTimeProgress(ref float progress)`: Advances `progress` by the frame's contribution based on `RateType`, then returns `motionCurve.Evaluate(progress)`.
    - `float EvaluatedFixedSpeedProgress(float targetValueToReach, ref float progress)`: Advances `progress` proportionally (`movementThisFrame / targetValueToReach`), then returns `motionCurve.Evaluate(progress)`.
    - `void ChangeRateValue(float rateValue)`: Updates the rate value at runtime.
- **Properties**:
    - `WaitForSeconds NextDelay`: Returns a `WaitForSeconds` for a randomly sampled delay duration from the `Bounds1D` delay range.
    - `float NextDelayInSeconds`: Returns the raw float delay sampled from the `Bounds1D` delay range.
    - `bool HasDelay`: Returns `true` if the configured delay range has non-zero size.
- **Enum — `LerpConfig.RateType`**:

    | Value | Behavior |
    |---|---|
    | `Duration` | Progress per frame = `Time.deltaTime / rateValue`. Completes in approximately `rateValue` seconds. |
    | `Speed` | Progress per frame = `Time.deltaTime * rateValue`. Use `EvaluatedFixedSpeedProgress` to additionally normalize by target distance. |

#### Example Usage
```c#
[SerializeField] LerpConfig moveConfig;

float progress = 0f;

void Update()
{
    float t = moveConfig.EvaluatedFixedTimeProgress(ref progress);
    transform.position = Vector3.Lerp(startPos, endPos, t);

    if (progress >= 1f)
        enabled = false;
}
```

#### Notes
- The `progress` variable must be maintained externally (usually as a field). `LerpConfig` reads and writes it via `ref` but does not own it.
- `AnimationCurve` output is not clamped by `LerpConfig` — if the curve overshoots above 1 or below 0, the lerp output will overshoot accordingly. This is intentional and enables bounce or anticipation effects.
- The delay system depends on `Bounds1D` from [Common Utilities](Common%20Utilities.md). `HasDelay` returns `true` when the delay range's `Size()` is non-zero.

---

### `ScaledLerpConfig`

#### Overview
**`ScaledLerpConfig`** wraps a `LerpConfig` and adds a parallel **scale output** track. Each frame, alongside the motion progress, it computes a `scaleFactor` value equal to `this.scaleFactor * scaleCurve.Evaluate(progress)`. This allows a single config to simultaneously drive both a positional/rotational lerp and a scale animation with independent curve shapes.

#### Members
- **Methods**:
    - `float EvaluatedFixedTimeProgress(ref float progress, ref float scaleFactor)`: Delegates to inner `LerpConfig.EvaluatedFixedTimeProgress`, then writes `scaleFactor = this.scaleFactor * scaleCurve.Evaluate(progress)`. Returns the curve-evaluated motion progress.
    - `float EvaluatedFixedSpeedProgress(float targetValueToReach, ref float progress, ref float scaleFactor)`: Same pattern delegating to `LerpConfig.EvaluatedFixedSpeedProgress`.
    - `void ChangeRateValue(float rateValue)`: Passthrough to inner `LerpConfig`.
- **Properties** *(passthroughs to inner `LerpConfig`)*:
    - `WaitForSeconds NextDelay`
    - `float NextDelayInSeconds`
    - `bool HasDelay`
- **Constructors**:
    - `ScaledLerpConfig(float scaleFactor, AnimationCurve scaleCurve, LerpConfig motionLerpConfig)`: Direct construction from an existing `LerpConfig`.
    - `ScaledLerpConfig(float scaleFactor, AnimationCurve scaleCurve, float rateValue, LerpConfig.RateType rateType, AnimationCurve motionCurve, Bounds1D delay)`: Fully expanded constructor that constructs the inner `LerpConfig` inline.

#### Example Usage
```c#
[SerializeField] ScaledLerpConfig impactConfig;

float progress = 0f;
float scaleFactor = 1f;

void Update()
{
    float t = impactConfig.EvaluatedFixedTimeProgress(ref progress, ref scaleFactor);
    transform.position = Vector3.Lerp(startPos, endPos, t);
    transform.localScale = Vector3.one * scaleFactor;
}
```

#### Notes
- The `scaleFactor` output is `this.scaleFactor * scaleCurve.Evaluate(progress)` — not clamped. Use a curve that returns `1` at rest if you want `scaleFactor` to default to the base `scaleFactor` value.
- The inner `LerpConfig` is a struct copy. Changes via `ChangeRateValue` apply to the copy stored inside `ScaledLerpConfig`, not to any external `LerpConfig` you may have passed in.

---

### `QuaternionHelper`

#### Overview
**`QuaternionHelper`** is a static utility class providing low-level quaternion decomposition operations. All methods work by isolating a single rotation axis (X, Y, or Z) from a full quaternion by discarding the other axis components and renormalizing the result, yielding a pure unit quaternion representing only the rotation around the target axis.

All extraction methods return `Quaternion.identity` in degenerate cases where the extracted pair has near-zero magnitude (threshold: `0.0001f`).

#### Members
- **Static Methods**:
    - `Quaternion XZPlanarRotation(Quaternion lastRotation, Quaternion currentRotation)`: Computes the rotation delta from `lastRotation` to `currentRotation`, then extracts only the **Y-axis (yaw)** component of that delta. Useful for isolating horizontal (planar) rotation change between two orientations.
- **Extension Methods** *(on `Quaternion`)*:
    - `Quaternion GetXAxisRotation(this Quaternion quaternion)`: Extracts and normalizes the pure X-axis rotation component.
    - `Quaternion GetYAxisRotation(this Quaternion quaternion)`: Extracts and normalizes the pure Y-axis rotation component.
    - `Quaternion GetZAxisRotation(this Quaternion quaternion)`: Extracts and normalizes the pure Z-axis rotation component.

#### Example Usage
```c#
// Isolate the yaw delta between two frames for a camera rig
Quaternion yawDelta = QuaternionHelper.XZPlanarRotation(lastCameraRotation, transform.rotation);
cameraRig.rotation = yawDelta * cameraRig.rotation;

// Extract how much pitch (X-axis) is in the current rotation
Quaternion pitchOnly = transform.rotation.GetXAxisRotation();
float pitchAngle = pitchOnly.eulerAngles.x;
```

#### Notes
- **`XZPlanarRotation`** operates in world space when passed `Transform.rotation` values, or in local space when passed `Transform.localRotation` values — be consistent within a single usage.
- Extracting a single axis from a compound rotation is an approximation. For rotations far from the identity or with strong compound twist, consider a formal swing-twist decomposition if precision is critical.
- The `0.0001f` magnitude threshold prevents division by near-zero in degenerate orientations (e.g., a rotation very close to 180° around an axis perpendicular to the extracted axis).

---

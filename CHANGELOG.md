# Changelog
All notable changes to this package will be documented in this file.

The format is based on [Keep a Changelog](http://keepachangelog.com/en/1.0.0/)
and this project adheres to [Semantic Versioning](http://semver.org/spec/v2.0.0.html).

## [0.1.1] - 2026-08-28

### **This is the first release of Unity Core C# Utilities**.

#### **Massive Package Migration: From PsigenVision Native C# Utilities**
- Migrated the most foundational portions of the PsigenVision Native C# Utilities package (com.psigenvision.utilities.native) into a this dependency package, `com.psigenvision.utilities.core` in order to (1) debloat the native utilities package, and (2) allow for more granular depenency chains for other packages to reduce dependency-bloat.

#### **Migration Manifest**
The following feature sets have been migrated to `com.psigenvision.utilities.core`:
1. Core Utilities - _renamed to "Common Utilities"_
2. Combinatorics Utilities
3. Editor Utilities
4. IO Utilities
5. Randomization Utilities
6. Testing Utilities

---
## [0.1.2] - 2026-09-01

**CAUTION:** _Editor Scripting Utilities entered here are considered experimental, and have yet to have corresponding detailed documentation. Use with caution_

### NEW `RectHelper` class added to **Common Utilities**
- Introduces several simple helper methods for shifting, resizing, or replacing portion of the Rect.
- Introduces several complex layout-based helper methods for prefix and suffix splitting of Rects, as well as horizontal splitting into any number of portions.
- Introduces some prefix/suffix splitting methods assuming the presence of a divider (a feature introduced in the GUIDecorator).

### NEW `PathValidator` and `RegexPatterns` classes added to **Common Utilities**
- Introduces helper methods geared towards checking the validity of a directory path, relative or absolute. 
- Provides detailed validation results in the form of a tuple of flags, including whether the path is null or consists only of whitespace, and whether it contains invalid characters.

### NEW `Predicates` class added to **Common Utilities**
- Introduces several `ResponsiveToggle` methods geared towards introducing pre- and post-change callbacks for toggles. This is particularly useful for implementing responsive UI elements that need to react to toggle state changes.

### NEW `Validator<T>`, `ValidatorQueue<T>`, and ValidatorSequence<T> structs added to **Common Utilities**
- Introduces structures for encapsulating validation of input/output data of a single type, including processing it into a corrected input/output of the same type in the case of failure. These validators can also be treated as no-processing validators, or no-validating data-processors.
- Validator<T> allows for validation/processing of a single input/output.
- ValidatorSequence<T> allows for the sequential processing of data through multiple validators all at once, in a all-or-nothing manner.
- ValidatorQueue<T> allows for the sequential processing of data through multiple validators either one at a time, in a all-or-nothing manner as if it were a sequence. 
- Implicit operators allow for easy conversion between ValidatorQueue<T> and ValidatorSequence<T>.
- Implicit operators allow for easy deconstruction and construction of Validator<T> to and from Func<T, bool> and Func<T, T>.

### NEW `GUIDecorator`, `Styles`, and `LabelHelper` classes added to **Editor Scripting Utilities**

#### Styles 
- GUIStyles for Areas, Boxes, Foldouts, Prefixes

#### EditorTextures 
- Gray blue schemes that return Texture2Ds - useful for backgrounds

#### LabelHelper
- extension methods for converting inputs into GUIContent, including combining current GUIContent with modified inputs (e.g. displays, tooltips, icons)


### NEW `EditorHelper`, `EditorGUIHelper`, `EditorLayoutHelper` classes added to **Editor Scripting Utilities**
editor helper - 
- Open Folder panel methods with validators that work directly with strings, and track changes via a bool return value.

#### EditorGUIHelper:
- PrefixDividerLabel method: draws a prefix label followed by a vertical divider line 
- DisplayField: Method for displaying a serialized property within a rect as a readonly label field in which its value is converted to a string
- DisplayInBox: Method for displaying a serialized property within a rect  in a help box as a readonly label field in which its value is converted to a string
- ResponsiveFoldout and ResponsiveFoldoutHeaderGroup methods that perform EditorGUI foldouts within a rect with change callbacks, label width configuration, and optionally shifting a provided row-rect by the used height for rect-height tracking.
- CopyTextField methods that process some string input into a string output that is displayed within a rect in a label field, with a copy button next to it that copies the processed displayed string to the clipboard. These methods also have configurable label width, button width, divider line drawing, and various other common GUIContent-related and GUIStyle-related inputs, as well as shifting of a provided row-rect by the used hieght for rect-height tracking.
- SelectDirectoryField methods that display a field within a rect for entering (text box) or displaying (label field) a path, a button that can open a folder selection dialog, validation and processing callbacks for the selected output, divider line drawing, various GUIContent-related and GUIStyle-related inputs, and optionally shifting a provided row-rect by the used height for rect-height tracking.
- StringField methods that display within a rect either readonly representation (label field) or editable input (text field) of a string with validation and processing of the output when changes are detected, along with configurable label width, field width, divider line drawing, various GUIContent-related and GUIStyle-related inputs, and optionally shifting a provided row-rect by the used height for rect-height tracking. 

#### EditorLayoutHelper:
- DisplayLayoutField: Method for displaying a serialized property in an EditorGUILayout context as a readonly label field in which its value is converted to a string
- DisplayInLayoutBox: Method for displaying a serialized property in an EditorGUILayout context in a help box as a readonly label field in which its value is converted to a string
- CopyTextLayoutField methods that process some string input into a string output that is displayed in an EditorGUILayout context in a label field, with a copy button next to it that copies the processed displayed string to the clipboard. These methods also have configurable label width, button width, divider line drawing, and various other common GUIContent-related and GUIStyle-related inputs, as well as shifting of a provided row-rect by the used hieght for rect-height tracking.
- SelectDirectoryLayoutField methods that display a field in an EditorGUILayout context for entering (text box) or displaying (label field) a path, a button that can open a folder selection dialog, validation and processing callbacks for the selected output, divider line drawing, various GUIContent-related and GUIStyle-related inputs, and optionally shifting a provided row-rect by the used height for rect-height tracking.
- StringLayoutField methods that display in an EditorGUILayout context either readonly representation (label field) or editable input (text field) of a string with validation and processing of the output when changes are detected, along with configurable label width, field width, divider line drawing, various GUIContent-related and GUIStyle-related inputs, and optionally shifting a provided row-rect by the used height for rect-height tracking.

### NEW `ModificationQueue` struct added to **Editor Scripting Utilities**
- Represents a queue structure specifically designed for managing and processing modifications to serialized properties in bulk at different stages. 
- Supports both reference-type (normal) and value-type (struct) properties driven by value-semantics with references to outer properties and relative paths.
- This class ensures that modifications are stored in a controlled sequence and provides methods for adding, removing, and processing queued modifications. 
- It is particularly useful in scenarios where changes need to be accumulated and handled in a FIFO order.

### ADDED methods to `EditorExtensions` class in **Editor Scripting Utilities**
- Added `GetText` Method: retrieves either the string value of a SerializedProperty, or its value converted to a string.
- Added `TypeMatch<T>` Method: determines whether the system type of a SerializedProperty matches the specified generic type T.

### ADDED New Methods to `StringExtensions` class in **Editor Scripting Utilities**
- Various C# naming specific sanitization and checking method for strings were added.
- Method Added: `IsCSharpKeyword` - Determines whether the specified string matches any reserved C# keyword.
- Method Added: `SanitizeInvalidCsharpCharacters` - Replaces any invalid C# characters with a string replacement, defaulting to '_'.
- Method Added: `SanitizeCSharpKeywords` - Replaces any C# keywords with the keyword prepended or appended with a string, defaulting to '_'.
- Method Added: `SanitizeWhitespaces` - Replaces any whitespace characters with a string replacement, defaulting to '_'.


### TODO:
- Refactor all  methods that use validator queue structs for validation in a sequence-manner to take ValidatorSequence<T> type parameters instead of ValidatorQueue<T>, as this will boost performance and still support ValidatorQueue<T> due to implicit conversion.
- Create variants for EditorGUIHelper.SelectDirectoryField methods that assume shared styling and no styling for button and text portions of the field within the contexts of both row-shifting and non-row-shifting strategies.
- Create more validated fields of various types based on the StringField architecture, expanding the range of supported data types and validation options.
- Add documentaiton for the new suite of editor scripting utilities.

---

## [0.1.4] - 2026-12-07

#### Fix: `VectorMath.Project2DToPlane` and `VectorExtensions.ProjectToPlane/Unsafe`
- Corrected incorrect parameter types of ProjectToPlane: xAxis2D and yAxis2D are declared as Vector2 instead of Vector3. Changed to Vector3.
- 
---
## [0.1.5] - 2026-12-07

#### ADDED: `GetAngleOnPlane`
- Added a new method `GetAngleOnPlane` to calculate the signed angle between two vectors on a specified plane.

---
## [0.1.6] - 2026-12-08

#### FIX: `FileUtilities`
- Enclosed the AssetDatabase.Refresh() call in conditional compilation directives to prevent errors during unity builds.

---
## [0.1.7] - 2026-12-22

### NEW Collections module
- **`FastUniqueList<T>`**: Generic collection combining `List<T>` and `HashSet<T>` for O(1) uniqueness checks with zero-overhead indexed iteration. Removal is O(1) (amortized) via swap-back strategy — element order is not preserved after removal.

### NEW Coroutines module
- **`WaitFor`**: Static utility class caching common coroutine yield instructions (`FixedUpdate`, `EndOfFrame`, `Seconds(float)`) to eliminate repeated allocations. Time-based waits are keyed by duration with `Mathf.Epsilon` floating-point tolerance.

### NEW Orienting module
- **`EulerPose`**: Serializable struct storing a world-space pose as `Vector3` position + Euler rotation, with `ToPose()` conversion and constructors from `Transform` or `Component`.
- **`LerpConfig`**: Serializable struct encapsulating curve-driven lerp motion with Duration or Speed rate modes and optional randomized delays via `Bounds1D`.
- **`ScaledLerpConfig`**: Wraps `LerpConfig` and adds a parallel scale-factor output track driven by an independent `AnimationCurve`.
- **`QuaternionHelper`**: Static class for axis decomposition — extracts pure X, Y, or Z rotation components from a quaternion, and isolates the planar (Y-axis) rotation delta between two quaternions.
- **Moved**: `VectorMath` and `VectorExtensions` are now part of the Orienting module.

### ADDED to Common Utilities
- **`Bounds1D`**: Serializable float range with random sampling, boundary checks, and `fixAtUpperBound` toggle. Supports symmetric ranges via `negateLowerBound`.
- **`BoundsInt1D`**: Integer equivalent of `Bounds1D`. `Next()` is inclusive on `upper` (uses `Random.Range(lower, upper + 1)`).
- **`Range1D`**: Simplified float range (From/To) for boundary and threshold checks — no random sampling.
- **`BoundsCylinderConfig`**: Serializable cylindrical volume with `Next(bool)` for random position sampling within a cylinder defined by center, radius, and `Bounds1D` height.

---
## [0.1.8] - 2026-12-22

### ADDED to Coroutines Utilities
- **`RoutineHelpers`**: A utility class for common coroutine operations, including `WaitToInvoke` methods that allow for delayed execution of callbacks.

---
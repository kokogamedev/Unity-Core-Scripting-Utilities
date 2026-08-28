# PsigenVision's Unity Core C# Utilities

**Package:** `com.psigenvision.utilities.core`  
**Version:** ^0.1.0  
**Namespace:** `PsigenVision.Utilities`

Welcome to **PsigenVision's Unity Core C# Utilities**, a growing suite of utility libraries designed to boost productivity and facilitate common tasks in Unity (and beyond). Whether you're shuffling lists, generating random values, battling editor scripting using IMGUI for structs, or need a couple of useful extensions, these utilities are meant to simplify your workflow.

**Disclaimer**:
> The code within this library spans quite a bit of time and evolved with my own skill level. As such, many scripts will most certainly have potential for improvement. I truly welcome advice and collaboration—it's how I learn! So, feel free to reach out! :)

**Check Out the Documentation!**
> I won't elaborate too much on the contents of this package within this README—rather, I recommend checking out the various files under _Documentation_, which detail each part of the package according to its use case and features!

**Relationship to Other PsigenVision Packages:**
> This package serves as the root of PsigenVision's utilities and non-utilities packages. It contains utilities and functions that target the most ubiquitous use cases.  

---

## Features

Here’s a peek into what this library offers:

### 1. **Common Utilities**
- Unified interfaces for immutable **and mutable** `Guid` and ID-based unique identifiers.
- Static classes for tracking application, editor, and scene lifecycles.
- Handy methods for working with strings, vectors, and collections.
- Methods for validating C# member names and generating unique names with ease, and additional handling for escaped strings.
- Methods for hashing strings and other primitives using FNV-1a and other algorithms. 
- Extended support for collection manipulation, including dynamic resizing of arrays.
- A lightweight interface for structured data retrieval.

### 2. **Randomization Utilities**
- Retrieve random elements from collections or Unity's `Bounds`.
- Shuffle lists using the Fisher-Yates algorithm (`DurstenShuffle`).
- Generate random long and double values within custom ranges.

### 3. **Extensive Collection Utilities**
- Extensions for `SortedList<TKey, List<TValue>>` for streamlined removal, cleanup, and operations.

### 4. **Combinatorics Utilities**
- Advanced operations for collection comparisons and processing.

    - **PrepareForUniqueComparison**: Merge collections into unique combined arrays.
    - **PrepareForUniqueComparisonBetween**: Split collections into unique and shared subsets.
    - **MakeUnique**: Remove duplicates from lists or arrays.
    - **ProcessUniquePairsRoutine**: Coroutine for iterating unique pairs within a collection.
    - **ProcessBipartiteSlice**: Coroutine for handling pairs across two collections.

### 5. **IO Utilities**
- Simple file and directory solutions for Unity and general-purpose IO tasks.
  > _Disclaimer_: This section was written early in my experience and is in need of refactoring. Updates in progress!

### 6. **Testing Utilities**
- Debug utilities for validating early logic and concepts during development.
  > _Disclaimer_: Absolutely still in the early stages! This is a pretty bare bones (but still useful) utility. It complements, but **does not replace**, unit testing!

### 7. **Editor Scripting Utilities**
#### `EditorExtensions`
- **Dynamic Value Retrieval/Assignment:** Provides methods to get or set values in serialized properties.
- **Type Information:** Retrieve `System.Type` of serialized fields.
- **Boxed Value Handling:** Update and manipulate `SerializedProperty.boxedValue` for nested struct serialization.

#### `ReflectionExtensions`
- **Advanced Field Reflection:** Access nested fields or array elements using dot-separated paths.
- **Field Mapping:** Retrieve field stacks for dynamic traversal.
- **Collection Parsing:** Handle array or IList elements for reflection.
- **Direct Value Assignment:** Set values inside structs or arrays with path-based navigation.

#### `EnumExtensions`
- **Index-based Enums:** Retrieve enums dynamically using their order index.
- **Unified Enum Handling:** Resolve enums for fields across different structures.

#### `StructGUI`
- **Struct Property Fields and Modification:** 
  - Provide methods for serializing non-UnityEngine.Object structs. 
  - Addressing common issues with persisting changes in the editor when serializing structs with custom property drawers and editors due to the nature of value semantics.

---

## Installation

The following two options are available for installing this package in the Unity Package Manager:
1. Github Link (recommended)
2. Scoped Registry 

Although both methods are viable, we recommend using the Github Link method as the the scoped registry is only hosted when my personal PC is active (verdaccio server).

### Installation via Github Link in Unity Package Manager
To use the utilities in your Unity project:

1. Install ["com.psigenvision.utilities.core"](https://github.com/kokogamedev/Unity-Core-Scripting-Utilities.git) as a dependency via Git URL or a local Unity folder.
2. Start using the utilities by including the required namespaces in your scripts. For example:
   ```c#
   using PsigenVision.Utilities.Randomization;
   ```

### Installation via Scoped Registry in Unity Package Manager
To use the utilities in your Unity project:

1. Add the PsigenVision scoped registry to your project via project settings or direct modification of the `.manifest` file:
   - You can add the registry via `Project Settings > Package Manager > Scoped Registries` entering the following:
     - Name: PsigenVision
     - URL: https://registry.psigenvision.com/
     - Scope: com.psigenvision
   - You can also add the registry directly to the `.manifest` file by adding the following lines:
     ```json
     "scopedRegistries": [
       {
         "name": "PsigenVision",
         "url": "https://registry.psigenvision.com/",
         "scopes": ["com.psigenvision"]
       }
     ]
     ```
2. Install `com.psigenvision.utilities.core`.

---


## Contributing

1. Fork the repository.
2. Create a new branch.
3. Submit a pull request with detailed information about your changes.

---

## Issues or Feedback?

If you encounter any bugs or have suggestions for improvements, please [open an issue](https://github.com/kokogamedev/Unity-Native-Scripting-Utilities/issues). I'd love your feedback!

---

## License

This project is licensed under the **MIT License**. See the [LICENSE](LICENSE) file for details.

---

## Final Notes

Thank you for checking out **PsigenVision Utilities**!

This library is a culmination of features and functions that grew with me on my learning journey. Hopefully, it will help with yours and make development in Unity easier and more fun. 🚀

---
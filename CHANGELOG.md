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
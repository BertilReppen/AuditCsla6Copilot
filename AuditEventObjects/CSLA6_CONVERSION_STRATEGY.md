# CSLA 6.x Conversion Strategy - Manual DI Pattern

## Overview
Converting ~4562 errors from CSLA legacy patterns to CSLA 6.x modern DI patterns.

## Main Error Categories

### 1. DataPortal Generic Type Arguments (Most Common)
**Error Pattern:** `Using the generic type 'DataPortal<T>' requires 1 type arguments`
**Files Affected:** Almost all generated files
**Solution:** Replace all `DataPortal` with `IDataPortal<T>` where T is the business object type

### 2. Missing DI Constructor Parameters
**Error Pattern:** `CSLA business objects must have a public constructor with no arguments`
**Files Affected:** Command objects
**Solution:** Add IDataPortal<T> parameter to constructors

### 3. Managed Backing Fields
**Error Pattern:** `Managed backing fields must be public, static and read-only`
**Files Affected:** Entity classes
**Solution:** Convert private fields to public static readonly PropertyInfo<T>

## Implementation Plan

### Phase 1: Automated Search & Replace
1. Replace all `DataPortal` with `IDataPortal<>` in generated files
2. Add generic type arguments based on class names
3. Fix constructor patterns in command objects

### Phase 2: Manual Fixes
1. Fix complex factory method calls
2. Update service registrations
3. Fix specific CSLA analyzer errors

### Phase 3: Testing & Validation
1. Build verification
2. Runtime testing
3. Performance validation

## File Categories

### A. Command Objects (~100+ files)
- Pattern: `*ExistsCommand.cs`, `*CountCommand.cs`
- Need: Constructor DI injection

### B. Entity Classes (~200+ files)  
- Pattern: `*.Generated.cs` entities
- Need: DataPortal property fixes, managed backing fields

### C. Collection Classes (~150+ files)
- Pattern: `*List.Generated.cs`
- Need: DataPortal fixes, factory method updates

### D. Root Objects (~50+ files)
- Pattern: Root entities
- Need: Full DI integration

## Expected Results
- Eliminate all 4562 compile errors
- Modernize to CSLA 6.x patterns
- Maintain existing functionality
- Prepare for future CSLA updates

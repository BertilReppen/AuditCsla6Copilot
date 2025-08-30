# CSLA 6.x Modern Dependency Injection Migration Template

This document provides a **reusable template** for migrating any CSLA business object project from the old pattern (passing IDataPortal as parameters) to the modern CSLA 6.x dependency injection patterns.

## 🎯 Projects This Template Can Be Applied To

### BusinessLogic2025_V6 Workspace Projects:
- **FhirBusinessObjects** - FHIR healthcare data objects
- **BusinessObjects36** - Legacy business objects  
- **AperturaHealthcareLibrary** - Core healthcare components
- **PersontjenestenService** - Person registry services
- **ApBusinessObjects5** - Core business objects
- **ApCommandObjects** - Command objects
- **MessageEReseptGen2** - Prescription messaging
- **EgenandelFrikort** - Healthcare exemption cards
- **Any other CSLA-based project**

## 📋 Template Structure

### Step 1: Identify Your Business Objects

Replace these placeholders with your actual classes:

### ✅ Entities (Root Objects)
- **[YourEntity].Generated.cs** - [Description of what this entity represents]
- **[AnotherEntity].Generated.cs** - [Description]

### ✅ Collections (Child Lists)
- **[YourEntity]List.Generated.cs** - Collection of [YourEntity] objects
- **[ChildEntity]List.Generated.cs** - Collection of child objects

### ✅ Commands
- **[YourEntity]ExistsCommand.cs** - Command to check if [YourEntity] exists
- **[YourEntity]CountCommand.cs** - Command to count [YourEntity] objects
- **[YourEntity]SearchCommand.cs** - Command to search [YourEntity] objects

## What Changes - Template Patterns

### Before (Old Pattern)
```csharp
// Static methods required IDataPortal to be passed as parameters
public static [YourEntity] New[YourEntity](IDataPortal<[YourEntity]> DataPortal)
public static [ChildEntity] New[ChildEntity](IDataPortal<[ChildEntity]> DataPortal)
public static [YourEntity]List GetAll(IDataPortal<[YourEntity]List> DataPortal)

// Usage required manual dependency resolution
var dataPortal = serviceProvider.GetRequiredService<IDataPortal<[YourEntity]>>();
var entity = [YourEntity].New[YourEntity](dataPortal);
var childDataPortal = serviceProvider.GetRequiredService<IDataPortal<[ChildEntity]>>();
var child = [ChildEntity].New[ChildEntity](childDataPortal);
```

### After (Modern CSLA 6.x Pattern)
```csharp
// Static methods use attribute-based dependency injection
[Create]
public static [YourEntity] New[YourEntity]()

[Create]
public static [ChildEntity] New[ChildEntity]()

[Fetch]
public static [YourEntity]List GetAll()

[Execute]
public static bool Exists([YourEntity]Criteria criteria)

// Usage is much cleaner - no manual dependency resolution needed
var entity = [YourEntity].New[YourEntity]();
var child = [ChildEntity].New[ChildEntity]();
var entityList = [YourEntity]List.GetAll();
```

## CSLA 6.x Attribute Reference

### Factory Method Attributes
- **`[Create]`** - For factory methods that create new instances
- **`[CreateChild]`** - For child object factory methods
- **`[Fetch]`** - For factory methods that fetch existing data
- **`[Delete]`** - For factory methods that delete data
- **`[Execute]`** - For command execution methods

### Pattern Examples by Business Object Type

#### Root Objects
```csharp
[Create]
public static [YourEntity] New[YourEntity]()

[Fetch] 
public static [YourEntity] GetBy[PrimaryKey](long id)

[Fetch] 
public static [YourEntity] GetBy[Identifier](string identifier)

[Delete]
public static void Delete[YourEntity](long id)
```

#### Child Objects
```csharp
[Create]
public static [ChildEntity] New[ChildEntity]()

[Fetch]
public static [ChildEntity] GetBy[ParentId][ChildId](long parentId, long childId)
```

#### Collections
```csharp
[CreateChild]
public static [YourEntity]List NewList()

[Fetch]
public static [YourEntity]List GetBy[ParentId](long parentId)

[Fetch]
public static [YourEntity]List GetAll()

[Fetch]
public static [YourEntity]List GetBy[Criteria]([YourEntity]Criteria criteria)
```

#### Commands
```csharp
[Execute]
public static [YourEntity]ExistsCommand Execute([YourEntity]Criteria criteria)

[Execute]
public static long Execute([YourEntity]CountCriteria criteria) // For count commands

[Execute]
public static [YourEntity]SearchResult Execute([YourEntity]SearchCriteria criteria)
```

## Domain-Specific Benefits Template

### 🏥 [Your Domain] Benefits
```csharp
// Complete [your domain] workflow - simplified!
public async Task<[YourEntity]> [YourWorkflowName]([Parameters])
{
    // 1. Create main entity
    var entity = [YourEntity].New[YourEntity]();
    entity.[Property1] = [value1];
    entity.[Property2] = [value2];
    entity = await entity.SaveAsync();

    // 2. Add related child entities
    var child = [ChildEntity].New[ChildEntity]();
    child.[ParentId] = entity.[PrimaryKey];
    child.[ChildProperty] = [childValue];
    await child.SaveAsync();

    // 3. Add collections if needed
    var collection = [YourEntity]List.GetBy[ParentId](entity.[PrimaryKey]);
    // Process collection...

    return entity;
}
```

### 🔒 [Your Domain] Specific Benefits
- **[Compliance Standard]**: Simplified [entity] creation for [use case]
- **[Regulation]**: Easy tracking of [business process]
- **[Industry Standard]**: Streamlined compliance with [specific requirements]

### 📊 Performance Improvements
- **Reduced Object Allocation**: No more manual IDataPortal instantiation
- **Better Memory Management**: CSLA handles dependency lifecycle automatically
- **Faster Execution**: Optimized data portal routing in CSLA 6.x

## Migration Steps Template

### 1. Update Your Startup Configuration

```csharp
// In Program.cs or Startup.cs
services.AddCsla(options =>
{
    options.DataPortal(dp =>
    {
        dp.AddClientSideDataPortal();
        dp.AddServerSideDataPortal();
    });
    
    options.Security(s =>
    {
        s.FlowSecurityPrincipalFromClient = true;
    });
});

// Or create your own convenience extension method
services.Add[YourProject]Services();
```

### 2. Update Your Service Classes

**Before:**
```csharp
public class [YourService]
{
    private readonly IDataPortal<[YourEntity]> _entityDataPortal;
    private readonly IDataPortal<[ChildEntity]> _childDataPortal;
    private readonly IDataPortal<[YourEntity]List> _listDataPortal;
    
    public [YourService](
        IDataPortal<[YourEntity]> entityDataPortal,
        IDataPortal<[ChildEntity]> childDataPortal,
        IDataPortal<[YourEntity]List> listDataPortal)
    {
        _entityDataPortal = entityDataPortal;
        _childDataPortal = childDataPortal;
        _listDataPortal = listDataPortal;
    }
    
    public async Task<[YourEntity]> Create[YourEntity]()
    {
        var entity = await [YourEntity].New[YourEntity]Async(_entityDataPortal);
        var child = await [ChildEntity].New[ChildEntity]Async(_childDataPortal);
        var list = await [YourEntity]List.GetAllAsync(_listDataPortal);
        // ...
    }
}
```

**After:**
```csharp
public class [YourService]
{
    // No need to inject IDataPortal instances anymore!
    
    public async Task<[YourEntity]> Create[YourEntity]()
    {
        var entity = await [YourEntity].New[YourEntity]Async();
        var child = await [ChildEntity].New[ChildEntity]Async();
        var list = await [YourEntity]List.GetAllAsync();
        // ...
    }
}
```

### 3. Update Factory Method Calls

**Remove IDataPortal Parameters from All Calls:**

| Old Pattern | New Pattern |
|-------------|-------------|
| `[YourEntity].New[YourEntity](dataPortal)` | `[YourEntity].New[YourEntity]()` |
| `[ChildEntity].New[ChildEntity](dataPortal)` | `[ChildEntity].New[ChildEntity]()` |
| `[YourEntity]List.GetAll(dataPortal)` | `[YourEntity]List.GetAll()` |
| `[YourEntity]ExistsCommand.Execute(criteria, dataPortal)` | `[YourEntity]ExistsCommand.Execute(criteria)` |

## Technical Implementation Template

### Package Dependencies to Add
```xml
<PackageReference Include="Csla" Version="6.2.2" />
<PackageReference Include="Microsoft.Extensions.DependencyInjection" Version="8.0.0" />
<PackageReference Include="Microsoft.Extensions.Hosting" Version="8.0.0" />
```

### Using Statements to Add
```csharp
using Csla.Configuration; // Required for DI attributes
```

### Async Method Improvements
- Remove unnecessary `.ContinueWith(t => t.Result)` patterns
- Simplify to direct `await DataPortal.FetchAsync<T>(criteria)`
- Better exception handling and task completion

## Conversion Checklist Template

### Business Objects to Update
- [ ] **[YourEntity].Generated.cs**
  - [ ] Add `[Create]`, `[Fetch]`, `[Delete]` attributes to factory methods
  - [ ] Remove IDataPortal parameters
  - [ ] Add `using Csla.Configuration;`

- [ ] **[ChildEntity].Generated.cs**
  - [ ] Add `[Create]`, `[Fetch]` attributes to factory methods
  - [ ] Simplify async methods
  - [ ] Add proper using statements

### Collections to Update
- [ ] **[YourEntity]List.Generated.cs**
  - [ ] Add `[CreateChild]`, `[Fetch]` attributes
  - [ ] Fix async method syntax
  - [ ] Improve performance

### Commands to Update
- [ ] **[YourEntity]ExistsCommand.cs**
  - [ ] Add `[Execute]` attribute
  - [ ] Simplify command execution

- [ ] **[YourEntity]CountCommand.cs**
  - [ ] Add `[Execute]` attribute
  - [ ] Streamline count operations

### Supporting Files to Create/Update
- [ ] **ServiceCollectionExtensions.cs** (New)
  - [ ] Extension method for easy CSLA service registration

- [ ] **[YourProject]UsageExample.cs** (New/Updated)
  - [ ] Comprehensive examples for all business objects
  - [ ] Domain-specific workflow examples
  - [ ] Before/after comparison code

- [ ] **[YourProject].csproj** (Updated)
  - [ ] Add required NuGet packages

## Implementation Steps

### Phase 1: Preparation
1. **📋 Inventory Business Objects**: List all entities, collections, and commands
2. **🔍 Identify Dependencies**: Find all IDataPortal usage patterns
3. **📝 Create Migration Plan**: Prioritize critical business objects first

### Phase 2: Core Conversion
4. **🏗️ Update Entities**: Add attributes, remove parameters
5. **📚 Update Collections**: Convert list factory methods
6. **⚡ Update Commands**: Simplify command execution

### Phase 3: Integration
7. **🔧 Update Services**: Remove IDataPortal dependencies from service classes
8. **🚀 Update Startup**: Configure CSLA services properly
9. **🧪 Update Tests**: Modify unit tests for new patterns

### Phase 4: Validation
10. **✅ Build and Test**: Ensure no compilation errors
11. **🔬 Integration Tests**: Verify business workflows still work
12. **📊 Performance Tests**: Validate improved performance

## Next Steps Template

1. **✅ Test All Factory Methods**: Verify all static methods work correctly
2. **✅ Update Application Startup**: Configure CSLA services in DI container  
3. **✅ Update Calling Code**: Remove IDataPortal parameters from method calls
4. **⏳ Run Integration Tests**: Ensure [domain] workflows still function correctly
5. **⏳ Performance Testing**: Validate improved performance characteristics
6. **⏳ Apply to Other Projects**: Use this pattern for other business object projects

## Compatibility Notes Template

- **Breaking Change**: All calling code must be updated to remove IDataPortal parameters
- **CSLA Version**: Requires CSLA 6.2.2 or higher  
- **Framework Support**: Compatible with .NET Framework 4.8 and .NET 9.0-windows
- **Database Access**: No changes needed to existing data access layers
- **Business Rules**: Existing business rules continue to work unchanged
- **[Your Domain] Specific**: [Any domain-specific compatibility notes]

## [Your Domain] Platform Impact Summary

This modernization improves the entire [Your Platform Name] by:

1. **🏗️ Simplified [Domain] APIs**: Cleaner [entity] management for [workflows]
2. **🔒 Enhanced Security**: Proper DI for [compliance standard] tracking  
3. **📊 Better Performance**: Reduced overhead in [domain] data processing
4. **🧪 Improved Testability**: Easier unit testing of [domain] workflows
5. **⚡ Reduced Complexity**: Less boilerplate in [domain] applications
6. **🔧 Better Maintainability**: Consistent patterns across all business objects

The entire [YourProject] project now follows modern .NET and CSLA 6.x best practices! 🚀

---

## How to Use This Template

### 1. **Copy This Document**
- Create a new file: `CSLA6_DI_Migration_[YourProjectName].md`
- Copy this entire template

### 2. **Customize for Your Project**
- Replace `[YourEntity]` with your actual entity names
- Replace `[YourDomain]` with your business domain (Healthcare, Finance, etc.)
- Replace `[YourProject]` with your actual project name
- Update the workflow examples with your business logic

### 3. **Follow the Checklist**
- Use the conversion checklist to track your progress
- Follow the phase-by-phase implementation steps
- Validate each phase before moving to the next

### 4. **Test and Validate**
- Build and test after each major change
- Run your existing unit tests
- Validate business workflows still function

This template provides everything you need to successfully migrate any CSLA business object project to CSLA 6.x! 📋✅

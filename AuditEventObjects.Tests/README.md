# AuditEventObjects Unit Test Project

This project contains comprehensive unit tests for the AuditEventObjects library, which provides CSLA-based business objects for healthcare audit event management.

## Project Structure

```
AuditEventObjects.Tests/
??? Infrastructure/
?   ??? BaseAuditEventTest.cs          # Base test class with DI setup
??? Entities/
?   ??? AuditEventTests.cs             # Tests for main AuditEvent entity
?   ??? AuditEventAgentTests.cs        # Tests for AuditEventAgent entity
?   ??? AuditEventEntityTests.cs       # Tests for AuditEventEntity entity
??? Collections/
?   ??? AuditEventAgentListTests.cs    # Tests for AuditEventAgentList
?   ??? AuditEventEntityListTests.cs   # Tests for AuditEventEntityList
??? Commands/
?   ??? AuditEventCommandTests.cs      # Tests for commands and criteria
??? Integration/
?   ??? AuditEventIntegrationTests.cs  # End-to-end workflow tests
??? Mocking/
?   ??? AuditEventMockingTests.cs      # Tests demonstrating mocking patterns
??? AuditEventObjects.Tests.csproj     # Project file
```

## Test Framework

- **Framework**: NUnit 3.14.0
- **Assertion Library**: FluentAssertions 6.12.0  
- **Mocking**: Moq 4.20.70
- **CSLA**: Version 6.2.2 with modern DI patterns
- **Target Frameworks**: .NET Framework 4.8 and .NET 9.0-windows

## Key Testing Features

### 1. Dependency Injection Setup
The `BaseAuditEventTest` class provides:
- Proper CSLA 6.x configuration with DI
- Service locator initialization
- Host builder setup for testing
- Extensible service configuration

### 2. Entity Testing
Comprehensive tests for all business objects:
- **AuditEvent**: Main audit event entity with all properties and business rules
- **AuditEventAgent**: Agent entities (who performed actions)
- **AuditEventEntity**: Entity records (what was affected)

### 3. Collection Testing  
Tests for CSLA business list collections:
- **AuditEventAgentList**: Collection operations, enumeration, searching
- **AuditEventEntityList**: Collection operations, enumeration, searching
- Child collection management through parent objects

### 4. Command Testing
Tests for CSLA command objects:
- **AuditEventCriteria**: Search criteria and parameter validation
- **Count Commands**: Agent and entity counting operations
- **Exists Commands**: Existence checking functionality

### 5. Integration Testing
Complete healthcare workflow scenarios:
- **Patient Record Access**: Complete audit with agents and entities
- **Medication Administration**: Medication-specific audit workflows  
- **Security Violations**: Security audit event creation
- **Multi-object Workflows**: Testing object relationships

### 6. Mocking Support
Demonstrates proper mocking patterns for:
- Service layer isolation
- Async method mocking
- Exception testing
- Parameter validation
- Callback verification

## Healthcare Scenarios Covered

### Patient Record Access Audit
```csharp
var auditEvent = await AuditEvent.NewAuditEventAsync();
auditEvent.TypeCode = "110112"; // Patient record access
auditEvent.ActionCode = "R"; // Read

// Who accessed (physician)
var physician = auditEvent.AuditEventAgentList.AddNew();
physician.WhoReference = "Practitioner/DOC123";
physician.WhoDisplay = "Dr. Sarah Johnson, MD";

// What was accessed (patient record)  
var patient = auditEvent.AuditEventEntityList.AddNew();
patient.WhatReference = "Patient/12345";
patient.WhatDisplay = "John Doe (DOB: 1985-01-01)";
```

### Medication Administration Audit
```csharp
var auditEvent = await AuditEvent.NewAuditEventAsync();
auditEvent.TypeCode = "110110"; // Patient record
auditEvent.ActionCode = "C"; // Create

// Nurse who administered
var nurse = auditEvent.AuditEventAgentList.AddNew();
nurse.WhoReference = "Practitioner/NURSE456";
nurse.WhoDisplay = "Jane Smith, RN";

// Medication administered
var medication = auditEvent.AuditEventEntityList.AddNew();
medication.WhatReference = "MedicationAdministration/MED-ADM-789";
medication.WhatDisplay = "Administered Lisinopril 10mg";
```

### Security Violation Audit
```csharp
var auditEvent = await AuditEvent.NewAuditEventAsync();
auditEvent.TypeCode = "110114"; // User Authentication
auditEvent.SeverityCode = "Major";
auditEvent.OutcomeCodeCode = "4"; // Major failure

// Unauthorized user attempt
var unauthorizedUser = auditEvent.AuditEventAgentList.AddNew();
unauthorizedUser.WhoDisplay = "Unknown user (IP: 192.168.1.100)";
```

## Running Tests

### Prerequisites
- Visual Studio 2022 or higher
- .NET Framework 4.8 Developer Pack
- .NET 9.0 SDK

### Command Line
```bash
# Run all tests
dotnet test

# Run with verbose output
dotnet test -v normal

# Run specific test category
dotnet test --filter "Category=Integration"

# Run tests for specific framework
dotnet test -f net48
dotnet test -f net9.0-windows
```

### Visual Studio
1. Build the solution
2. Open Test Explorer (Test ? Test Explorer)
3. Run All Tests or run specific test categories

## Test Categories

Tests are organized by functionality:
- **Entity Tests**: Individual business object testing
- **Collection Tests**: List and collection behavior
- **Command Tests**: Command pattern and criteria testing  
- **Integration Tests**: End-to-end workflows
- **Mocking Tests**: Service isolation and mocking patterns

## CSLA 6.x Features Tested

### Modern Dependency Injection
- Service locator pattern implementation
- Automatic service resolution
- Factory method attributes (`[Create]`, `[Fetch]`, `[Execute]`)

### Business Object Features
- Property validation and business rules
- Child object relationships
- Lazy loading of child collections
- Serialization support

### Data Portal Operations
- CRUD operations (Create, Read, Update, Delete)
- Async method support
- Command execution
- Existence checking

## Healthcare Compliance

The tests ensure compliance with healthcare standards:
- **HIPAA**: Proper audit logging of patient data access
- **FHIR**: Healthcare resource reference patterns
- **DICOM**: Medical imaging audit codes
- **HL7**: Healthcare messaging standards

## Coverage Areas

### Functional Coverage
- ? All public methods and properties
- ? Business rule validation
- ? Exception handling
- ? Async operation support
- ? Child collection management

### Healthcare Coverage  
- ? Patient record access auditing
- ? Medication administration tracking
- ? Security violation reporting
- ? Healthcare provider identification
- ? Medical device interaction logging

### Technical Coverage
- ? CSLA framework integration
- ? Dependency injection patterns
- ? Service locator functionality
- ? Serialization capabilities
- ? Multi-target framework support

## Contributing

When adding new tests:
1. Inherit from `BaseAuditEventTest` for consistent setup
2. Use FluentAssertions for readable assertions
3. Include healthcare scenario tests where applicable
4. Add both sync and async test variants
5. Use descriptive test names following pattern: `Method_Scenario_ExpectedResult`

## Dependencies

### Core Framework
- **CSLA 6.2.2**: Business object framework
- **Microsoft.Extensions.DependencyInjection 8.0.0**: Dependency injection
- **Microsoft.Extensions.Hosting 8.0.0**: Host builder support

### Testing Framework
- **NUnit 3.14.0**: Test framework
- **NUnit3TestAdapter 4.5.0**: Visual Studio integration
- **Microsoft.NET.Test.Sdk 17.8.0**: Test SDK

### Utilities
- **FluentAssertions 6.12.0**: Fluent assertion library
- **Moq 4.20.70**: Mocking framework

## Notes

- Tests are designed to work without requiring actual database connections
- Mock services can be used for isolated unit testing
- Integration tests demonstrate complete workflows
- All tests support both .NET Framework 4.8 and .NET 9.0-windows
- Healthcare scenarios follow real-world audit patterns
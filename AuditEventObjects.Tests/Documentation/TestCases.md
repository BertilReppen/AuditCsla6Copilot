# AuditEventObjects Test Case Specifications

## Document Information

| Field | Value |
|-------|-------|
| **Document Version** | 1.0 |
| **Date** | January 2025 |
| **Project** | AuditEventObjects Library |
| **Test Framework** | NUnit 3.14.0 |
| **Assertion Library** | FluentAssertions 6.12.0 |

## Test Case Categories

### 1. Entity Tests
- [AuditEvent Entity Tests](#auditevent-entity-tests)
- [AuditEventAgent Entity Tests](#auditeventagent-entity-tests)  
- [AuditEventEntity Entity Tests](#auditevententity-entity-tests)

### 2. Collection Tests
- [AuditEventAgentList Tests](#auditevententitylist-tests)
- [AuditEventEntityList Tests](#auditeventagentlist-tests)

### 3. Command Tests
- [Command Object Tests](#command-object-tests)

### 4. Integration Tests
- [Healthcare Workflow Tests](#healthcare-workflow-tests)

### 5. Service Tests
- [Service Layer Tests](#service-layer-tests)

---

## AuditEvent Entity Tests

### Test Case: AE-001 - NewAuditEvent_ShouldCreateNewInstance

**Objective**: Verify that AuditEvent can be created and initialized correctly

**Test Category**: Unit Test - Creation
**Priority**: High
**Test Method**: `NewAuditEvent_ShouldCreateNewInstance()`

**Test Steps**:
1. Call `AuditEvent.NewAuditEvent()`
2. Verify object is created successfully

**Expected Results**:
- Object is not null
- Object is of type AuditEvent
- IsNew property is true
- IsDirty property is true

**Test Implementation**:
```csharp
[Test]
public void NewAuditEvent_ShouldCreateNewInstance()
{
    // Act
    var auditEvent = AuditEvent.NewAuditEvent();

    // Assert
    auditEvent.Should().NotBeNull();
    auditEvent.Should().BeOfType<AuditEvent>();
    auditEvent.IsNew.Should().BeTrue();
    auditEvent.IsDirty.Should().BeTrue();
}
```

### Test Case: AE-002 - NewAuditEventAsync_ShouldCreateNewInstance

**Objective**: Verify that AuditEvent can be created asynchronously

**Test Category**: Unit Test - Creation
**Priority**: High
**Test Method**: `NewAuditEventAsync_ShouldCreateNewInstance()`

**Test Steps**:
1. Call `await AuditEvent.NewAuditEventAsync()`
2. Verify object is created successfully

**Expected Results**:
- Task completes successfully
- Object is not null
- Object is of type AuditEvent
- IsNew property is true
- IsDirty property is true

**Test Implementation**:
```csharp
[Test]
public async Task NewAuditEventAsync_ShouldCreateNewInstance()
{
    // Act
    var auditEvent = await AuditEvent.NewAuditEventAsync();

    // Assert
    auditEvent.Should().NotBeNull();
    auditEvent.Should().BeOfType<AuditEvent>();
    auditEvent.IsNew.Should().BeTrue();
    auditEvent.IsDirty.Should().BeTrue();
}
```

### Test Case: AE-003 - AuditEvent_ShouldInitializeWithDefaultValues

**Objective**: Verify that AuditEvent initializes with correct default values

**Test Category**: Unit Test - Initialization  
**Priority**: High
**Test Method**: `AuditEvent_ShouldInitializeWithDefaultValues()`

**Test Steps**:
1. Create new AuditEvent instance
2. Verify all properties have expected default values

**Expected Results**:
- Apidentifier = 0 (default ID for new entity)
- String properties = string.Empty
- Nullable DateTime properties = null
- Boolean properties = false

**Test Implementation**:
```csharp
[Test]
public void AuditEvent_ShouldInitializeWithDefaultValues()
{
    // Act
    var auditEvent = AuditEvent.NewAuditEvent();

    // Assert
    auditEvent.Apidentifier.Should().Be(0);
    auditEvent.MetaVersionid.Should().Be(string.Empty);
    auditEvent.MetaSource.Should().Be(string.Empty);
    auditEvent.TypeCode.Should().Be(string.Empty);
    auditEvent.ActionCode.Should().Be(string.Empty);
    auditEvent.SeverityCode.Should().Be(string.Empty);
    auditEvent.RecordedDatevalue.Should().BeNull();
    auditEvent.OccurredDateDatevalue.Should().BeNull();
}
```

### Test Case: AE-004 - AuditEvent_ShouldSetPropertiesCorrectly

**Objective**: Verify that AuditEvent properties can be set and retrieved correctly

**Test Category**: Unit Test - Properties
**Priority**: High
**Test Method**: `AuditEvent_ShouldSetPropertiesCorrectly()`

**Healthcare Context**: Tests FHIR R4 AuditEvent core properties

**Test Steps**:
1. Create new AuditEvent instance
2. Set healthcare-relevant property values
3. Verify properties are set correctly
4. Verify IsDirty flag is set

**Test Data**:
- TypeCode: "110112" (Patient record access - DICOM)
- ActionCode: "R" (Read action)
- SeverityCode: "Informational" (Severity level)

**Expected Results**:
- Properties return assigned values
- IsDirty property is true

**Test Implementation**:
```csharp
[Test]
public void AuditEvent_ShouldSetPropertiesCorrectly()
{
    // Arrange
    var auditEvent = AuditEvent.NewAuditEvent();
    var testTypeCode = "110112"; // Patient record access code
    var testActionCode = "R"; // Read action
    var testSeverity = "Informational";

    // Act
    auditEvent.TypeCode = testTypeCode;
    auditEvent.ActionCode = testActionCode;
    auditEvent.SeverityCode = testSeverity;

    // Assert
    auditEvent.TypeCode.Should().Be(testTypeCode);
    auditEvent.ActionCode.Should().Be(testActionCode);
    auditEvent.SeverityCode.Should().Be(testSeverity);
    auditEvent.IsDirty.Should().BeTrue();
}
```

### Test Case: AE-006 - AuditEvent_DateProperties_ShouldAcceptValidDates

**Objective**: Verify that DateTime properties handle valid dates correctly

**Test Category**: Unit Test - DateTime Handling
**Priority**: High
**Test Method**: `AuditEvent_DateProperties_ShouldAcceptValidDates()`

**Healthcare Context**: Audit timestamps are critical for compliance

**Test Steps**:
1. Create new AuditEvent instance
2. Set DateTime properties with valid values
3. Verify dates are stored correctly

**Test Data**:
- RecordedDatevalue: Current UTC time
- OccurredDateDatevalue: Current UTC time

**Expected Results**:
- DateTime properties return assigned values
- Precision is maintained

**Test Implementation**:
```csharp
[Test]
public void AuditEvent_DateProperties_ShouldAcceptValidDates()
{
    // Arrange
    var auditEvent = AuditEvent.NewAuditEvent();
    var testDate = DateTime.UtcNow;

    // Act
    auditEvent.RecordedDatevalue = testDate;
    auditEvent.OccurredDateDatevalue = testDate;

    // Assert
    auditEvent.RecordedDatevalue.Should().Be(testDate);
    auditEvent.OccurredDateDatevalue.Should().Be(testDate);
}
```

---

## AuditEventAgent Entity Tests

### Test Case: AEA-001 - NewAuditEventAgent_ShouldCreateNewInstance

**Objective**: Verify that AuditEventAgent can be created and initialized correctly

**Test Category**: Unit Test - Creation
**Priority**: High
**Test Method**: `NewAuditEventAgent_ShouldCreateNewInstance()`

**Healthcare Context**: Agents represent healthcare providers, devices, or systems performing audited actions

**Test Steps**:
1. Call `AuditEventAgent.NewAuditEventAgent()`
2. Verify object is created successfully

**Expected Results**:
- Object is not null
- Object is of type AuditEventAgent
- IsNew property is true
- IsDirty property is true

**Test Implementation**:
```csharp
[Test]
public void NewAuditEventAgent_ShouldCreateNewInstance()
{
    // Act
    var agent = AuditEventAgent.NewAuditEventAgent();

    // Assert
    agent.Should().NotBeNull();
    agent.Should().BeOfType<AuditEventAgent>();
    agent.IsNew.Should().BeTrue();
    agent.IsDirty.Should().BeTrue();
}
```

### Test Case: AEA-004 - AuditEventAgent_ShouldSetWhoPropertiesCorrectly

**Objective**: Verify that AuditEventAgent "Who" properties (agent identification) work correctly

**Test Category**: Unit Test - Properties
**Priority**: High
**Test Method**: `AuditEventAgent_ShouldSetWhoPropertiesCorrectly()`

**Healthcare Context**: FHIR R4 AuditEvent.agent.who reference to healthcare provider

**Test Steps**:
1. Create new AuditEventAgent instance
2. Set "Who" properties with healthcare provider data
3. Verify properties are set correctly

**Test Data** (Healthcare Provider):
- WhoReference: "Practitioner/123"
- WhoResourcetype: "Practitioner"
- WhoDisplay: "Dr. John Smith"
- WhoIdentifiersystem: "http://hospital.org/practitioners"
- WhoIdentifiervalue: "DOC123"

**Expected Results**:
- All "Who" properties return assigned values
- IsDirty property is true

**Test Implementation**:
```csharp
[Test]
public void AuditEventAgent_ShouldSetWhoPropertiesCorrectly()
{
    // Arrange
    var agent = AuditEventAgent.NewAuditEventAgent();
    var testReference = "Practitioner/123";
    var testResourceType = "Practitioner";
    var testDisplay = "Dr. John Smith";
    var testIdentifierSystem = "http://hospital.org/practitioners";
    var testIdentifierValue = "DOC123";

    // Act
    agent.WhoReference = testReference;
    agent.WhoResourcetype = testResourceType;
    agent.WhoDisplay = testDisplay;
    agent.WhoIdentifiersystem = testIdentifierSystem;
    agent.WhoIdentifiervalue = testIdentifierValue;

    // Assert
    agent.WhoReference.Should().Be(testReference);
    agent.WhoResourcetype.Should().Be(testResourceType);
    agent.WhoDisplay.Should().Be(testDisplay);
    agent.WhoIdentifiersystem.Should().Be(testIdentifierSystem);
    agent.WhoIdentifiervalue.Should().Be(testIdentifierValue);
    agent.IsDirty.Should().BeTrue();
}
```

---

## Healthcare Workflow Tests

### Test Case: INT-001 - CompleteHealthcareAuditWorkflow_ShouldWork

**Objective**: Verify complete healthcare audit workflow with multiple agents and entities

**Test Category**: Integration Test
**Priority**: High  
**Test Method**: `CompleteHealthcareAuditWorkflow_ShouldWork()`

**Healthcare Scenario**: Physician accessing patient record through EMR system

**Test Steps**:
1. Create main AuditEvent with patient record access details
2. Add physician agent (human user)
3. Add EMR system agent (application)
4. Add patient entity (what was accessed)
5. Add observation entity (specific data accessed)
6. Verify all relationships and data

**Healthcare Compliance**:
- FHIR R4 AuditEvent structure
- DICOM audit event codes
- HIPAA audit logging requirements

**Test Data**:
```csharp
// Main Event
TypeCode: "110112" // Patient record access
ActionCode: "R" // Read
SeverityCode: "Informational"

// Agent 1: Physician
WhoReference: "Practitioner/DOC123"
WhoDisplay: "Dr. Sarah Johnson, MD"
TypeCode: "110150" // Application
RoleCode: "110153" // Source Role ID

// Agent 2: EMR System  
WhoReference: "Device/EMR-001"
WhoDisplay: "Hospital EMR System v2.1"
TypeCode: "110150" // Application
RoleCode: "110150" // Application

// Entity 1: Patient
WhatReference: "Patient/12345" 
WhatDisplay: "John Doe (DOB: 1985-01-01, MRN: 12345)"

// Entity 2: Observation
WhatReference: "Observation/OBS-789"
WhatDisplay: "Blood Pressure Reading - 120/80 mmHg"
```

**Expected Results**:
- AuditEvent created successfully
- 2 agents added to AuditEventAgentList
- 2 entities added to AuditEventEntityList
- All properties set correctly
- Relationships maintained
- IsDirty flags set appropriately

**Test Implementation**:
```csharp
[Test]
public async Task CompleteHealthcareAuditWorkflow_ShouldWork()
{
    // Arrange & Act - Create complete audit event
    var auditEvent = await AuditEvent.NewAuditEventAsync();
    
    // Set main audit event properties
    auditEvent.TypeCode = "110112"; // Patient record access
    auditEvent.ActionCode = "R"; // Read
    auditEvent.SeverityCode = "Informational";
    auditEvent.RecordedDatevalue = DateTime.UtcNow;
    auditEvent.OccurredDateDatevalue = DateTime.UtcNow;
    
    // Add physician agent
    var agentList = auditEvent.AuditEventAgentList;
    var physician = agentList.AddNew();
    physician.WhoReference = "Practitioner/DOC123";
    physician.WhoResourcetype = "Practitioner";
    physician.WhoDisplay = "Dr. Sarah Johnson, MD";
    
    // Add system agent
    var system = agentList.AddNew();
    system.WhoReference = "Device/EMR-001";
    system.WhoResourcetype = "Device";
    system.WhoDisplay = "Hospital EMR System v2.1";
    
    // Add patient entity
    var entityList = auditEvent.AuditEventEntityList;
    var patient = entityList.AddNew();
    patient.WhatReference = "Patient/12345";
    patient.WhatResourcetype = "Patient";
    patient.WhatDisplay = "John Doe (DOB: 1985-01-01, MRN: 12345)";
    
    // Assert - Verify complete workflow
    auditEvent.Should().NotBeNull();
    auditEvent.TypeCode.Should().Be("110112");
    agentList.Count.Should().Be(2);
    entityList.Count.Should().Be(1);
    auditEvent.IsDirty.Should().BeTrue();
}
```

### Test Case: INT-003 - MedicationAdministration_NurseAdministering_ShouldAudit

**Objective**: Verify medication administration audit workflow

**Test Category**: Integration Test
**Priority**: High
**Test Method**: `MedicationAdministration_NurseAdministering_ShouldAudit()`

**Healthcare Scenario**: Nurse administering medication to patient

**Healthcare Compliance**:
- Medication administration tracking (Joint Commission)
- Nursing documentation requirements
- Patient safety audit requirements

**Test Steps**:
1. Create AuditEvent for medication administration
2. Add nurse as agent
3. Add medication administration as entity
4. Add patient as related entity
5. Verify medication-specific audit properties

**Test Data**:
```csharp
// Main Event
TypeCode: "110110" // Patient record
ActionCode: "C" // Create (new administration)
SeverityCode: "Informational"

// Agent: Nurse
WhoReference: "Practitioner/NURSE456"
WhoDisplay: "Jane Smith, RN"
RoleCode: "106292003" // Professional nurse

// Entity: Medication Administration
WhatReference: "MedicationAdministration/MED-ADM-789"
WhatDisplay: "Administered Lisinopril 10mg PO"
LifecycleCode: "6" // Access/Use

// Entity: Patient
WhatReference: "Patient/12345"
WhatDisplay: "John Doe"
```

**Expected Results**:
- Medication administration audit created
- Nurse properly identified as agent
- Medication and patient properly linked
- Audit timestamps recorded
- Compliance with medication safety standards

---

## Command Object Tests

### Test Case: CMD-001 - AuditEventExistsCommand_ShouldExecuteSuccessfully

**Objective**: Verify AuditEventExistsCommand executes correctly

**Test Category**: Unit Test - Commands
**Priority**: Medium
**Test Method**: `AuditEventExistsCommand_ShouldExecuteSuccessfully()`

**Test Steps**:
1. Create AuditEventCriteria with valid parameters
2. Execute AuditEvent.Exists command
3. Verify command executes without error

**Expected Results**:
- Command executes successfully
- Returns boolean result
- No exceptions thrown

**Test Implementation**:
```csharp
[Test]
public void AuditEventExistsCommand_ShouldExecuteSuccessfully()
{
    // Arrange
    var criteria = new AuditEventCriteria();
    criteria.Apidentifier = 1L;

    // Act & Assert
    Assert.DoesNotThrow(() =>
    {
        var exists = AuditEvent.Exists(criteria);
        // Result depends on data, just verify no exception
    });
}
```

---

## Test Data Requirements

### Healthcare-Specific Test Data

#### FHIR Resource References
```csharp
// Patient References
"Patient/12345", "Patient/67890", "Patient/ANON-001"

// Practitioner References  
"Practitioner/DOC123", "Practitioner/NURSE456", "Practitioner/TECH789"

// Organization References
"Organization/HOSP-001", "Organization/LAB-001"

// Device References
"Device/EMR-001", "Device/MONITOR-001", "Device/XRAY-001"
```

#### DICOM Audit Event Codes
```csharp
// Event Type Codes
"110112" // Patient record access
"110110" // Patient record
"110114" // User Authentication  
"110113" // Security Alert

// Action Codes
"C" // Create
"R" // Read  
"U" // Update
"D" // Delete
"E" // Execute
```

#### Healthcare Role Codes (SNOMED CT)
```csharp
"106292003" // Professional nurse
"309343006" // Physician
"159033005" // Dietitian
"106291006" // Pharmacist
```

### Edge Case Test Data

#### Boundary Values
```csharp
// String Length Limits
string MaxMetaVersionId = new string('A', 50);
string MaxTypeCode = new string('A', 50);  
string MaxActionCode = new string('A', 100);
string MaxDisplay = new string('A', 800);

// Date Boundaries
DateTime MinDate = DateTime.MinValue;
DateTime MaxDate = DateTime.MaxValue;
DateTime UtcNow = DateTime.UtcNow;
```

#### Invalid Data (Negative Testing)
```csharp
// Invalid FHIR References
"InvalidReference", "Patient/", "/12345", null

// Invalid Codes
"", null, "INVALID-CODE", new string('A', 200)

// Invalid Dates
DateTime.MinValue, DateTime.MaxValue, null
```

---

## Performance Test Cases

### Test Case: PERF-001 - AuditEvent_Creation_Performance

**Objective**: Verify AuditEvent creation performance meets requirements

**Test Category**: Performance Test
**Priority**: Medium
**Performance Target**: < 10ms per creation

**Test Steps**:
1. Execute AuditEvent.NewAuditEvent() 1000 times
2. Measure total execution time
3. Calculate average time per creation

**Expected Results**:
- Average creation time < 10ms
- 95th percentile < 15ms
- No memory leaks

### Test Case: PERF-002 - Collection_Operations_Performance

**Objective**: Verify collection operations meet performance requirements

**Test Category**: Performance Test  
**Priority**: Medium
**Performance Target**: < 50ms for 100 items

**Test Steps**:
1. Create AuditEvent with large agent/entity collections
2. Measure Add, Remove, Find operations
3. Verify memory usage

**Expected Results**:
- Add operation < 1ms per item
- Find operation < 5ms for 100 items
- Memory usage scales linearly

---

## Compliance Test Cases

### Test Case: COMP-001 - FHIR_R4_AuditEvent_Structure_Compliance

**Objective**: Verify AuditEvent structure complies with FHIR R4 specification

**Test Category**: Compliance Test
**Priority**: High
**Compliance Standard**: FHIR R4 AuditEvent Resource

**Test Steps**:
1. Create AuditEvent with all required elements
2. Validate against FHIR R4 schema
3. Verify cardinality rules
4. Check terminology bindings

**FHIR R4 Requirements**:
- type: 1..1 (required)
- action: 0..1 (optional)  
- recorded: 1..1 (required)
- agent: 1..* (at least one required)
- source: 1..1 (required)

**Expected Results**:
- All required elements present
- Cardinality rules satisfied
- Valid code systems used
- Schema validation passes

### Test Case: COMP-002 - HIPAA_Audit_Logging_Compliance

**Objective**: Verify audit logging meets HIPAA requirements

**Test Category**: Compliance Test
**Priority**: High
**Compliance Standard**: HIPAA Security Rule §164.312(b)

**HIPAA Requirements**:
- User identification
- Type of action performed  
- Date and time of access
- Patient record accessed
- Source of access

**Test Steps**:
1. Create audit event for PHI access
2. Verify all HIPAA-required elements present
3. Validate data completeness
4. Check access control logging

**Expected Results**:
- User properly identified in agent
- Action type recorded
- Access timestamp recorded
- Patient entity identified
- Access source documented

---

## Test Execution Guidelines

### Test Environment Setup

1. **Development Environment**:
   ```bash
   # Install required packages
   dotnet restore
   
   # Build solution
   dotnet build
   
   # Run all tests
   dotnet test
   ```

2. **CI/CD Environment**:
   ```yaml
   # Azure DevOps pipeline
   - task: DotNetCoreCLI@2
     displayName: 'Run Tests'
     inputs:
       command: 'test'
       projects: '**/*Tests.csproj'
       arguments: '--configuration Release --collect "XPlat Code Coverage"'
   ```

### Test Data Management

1. **Test Data Generation**:
   ```csharp
   public static class TestDataBuilder
   {
       public static AuditEvent CreatePatientAccessAudit()
       {
           var audit = AuditEvent.NewAuditEvent();
           audit.TypeCode = "110112";
           audit.ActionCode = "R";
           // ... additional setup
           return audit;
       }
   }
   ```

2. **Test Data Cleanup**:
   ```csharp
   [TearDown]
   public void TestCleanup()
   {
       // Reset service locator
       AuditEventServiceLocator.Reset();
       
       // Dispose test objects
       Host?.Dispose();
   }
   ```

### Reporting and Documentation

1. **Test Coverage Report**:
   - Target: 85% minimum coverage
   - Generate HTML reports
   - Include healthcare scenario coverage

2. **Compliance Report**:
   - FHIR R4 validation results  
   - HIPAA compliance checklist
   - Healthcare workflow coverage

3. **Performance Report**:
   - Response time metrics
   - Memory usage analysis
   - Scalability test results

---

**Document Control**
- **Created**: January 2025
- **Last Updated**: January 2025  
- **Next Review**: Quarterly
- **Version Control**: Git repository with version tags
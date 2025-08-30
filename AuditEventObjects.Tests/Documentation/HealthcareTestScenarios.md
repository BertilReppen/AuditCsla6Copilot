# Healthcare Audit Test Scenarios

## Overview

This document provides comprehensive healthcare audit test scenarios for the AuditEventObjects library. These scenarios are based on real-world healthcare workflows and ensure compliance with FHIR R4, DICOM, and HIPAA audit requirements.

## Table of Contents

1. [Patient Access Scenarios](#patient-access-scenarios)
2. [Clinical Documentation Scenarios](#clinical-documentation-scenarios)
3. [Medication Management Scenarios](#medication-management-scenarios)
4. [Diagnostic Imaging Scenarios](#diagnostic-imaging-scenarios)
5. [Security and Compliance Scenarios](#security-and-compliance-scenarios)
6. [Emergency Care Scenarios](#emergency-care-scenarios)
7. [Administrative Scenarios](#administrative-scenarios)
8. [Integration and Interoperability Scenarios](#integration-and-interoperability-scenarios)

---

## Patient Access Scenarios

### Scenario PA-001: Physician Accessing Patient EHR

**Clinical Context**: Primary care physician reviewing patient's complete medical history during routine appointment

**Participants**:
- **Agent**: Dr. Sarah Johnson, MD (Primary Care)
- **System**: Hospital EMR System v2.1
- **Patient**: John Doe (DOB: 1985-01-01, MRN: 12345)

**Audit Event Details**:
```csharp
[Test]
public void PhysicianEHRAccess_RoutineAppointment_ShouldAudit()
{
    // Arrange
    var auditEvent = AuditEvent.NewAuditEvent();
    
    // Main audit event
    auditEvent.TypeCode = "110112"; // Patient record access (DICOM)
    auditEvent.ActionCode = "R"; // Read action
    auditEvent.SeverityCode = "Informational";
    auditEvent.OutcomeCodeCode = "0"; // Success
    auditEvent.RecordedDatevalue = DateTime.UtcNow;
    auditEvent.OccurredDateDatevalue = DateTime.UtcNow.AddMinutes(-5);
    
    // Physician agent
    var physician = auditEvent.AuditEventAgentList.AddNew();
    physician.WhoReference = "Practitioner/DOC123";
    physician.WhoResourcetype = "Practitioner";
    physician.WhoDisplay = "Dr. Sarah Johnson, MD";
    physician.TypeCode = "110150"; // Application User
    physician.RoleCode = "309343006"; // Physician (SNOMED CT)
    physician.WhoIdentifiersystem = "http://hospital.org/practitioners";
    physician.WhoIdentifiervalue = "DOC123";
    
    // EMR System agent
    var emrSystem = auditEvent.AuditEventAgentList.AddNew();
    emrSystem.WhoReference = "Device/EMR-001";
    emrSystem.WhoResourcetype = "Device";
    emrSystem.WhoDisplay = "Hospital EMR System v2.1";
    emrSystem.TypeCode = "110150"; // Application
    emrSystem.NetworkAccessPointReference = "192.168.1.100";
    
    // Patient entity
    var patient = auditEvent.AuditEventEntityList.AddNew();
    patient.WhatReference = "Patient/12345";
    patient.WhatResourcetype = "Patient";
    patient.WhatDisplay = "John Doe (DOB: 1985-01-01, MRN: 12345)";
    patient.WhatIdentifiersystem = "http://hospital.org/mrn";
    patient.WhatIdentifiervalue = "12345";
    
    // Assert
    auditEvent.Should().NotBeNull();
    auditEvent.AuditEventAgentList.Count.Should().Be(2);
    auditEvent.AuditEventEntityList.Count.Should().Be(1);
    auditEvent.TypeCode.Should().Be("110112");
    physician.RoleCode.Should().Be("309343006");
}
```

**Healthcare Standards**:
- **HIPAA**: Access control logging (§164.312(a)(2)(i))
- **FHIR R4**: AuditEvent resource structure
- **DICOM**: RFC 3881 audit message format

---

### Scenario PA-002: Emergency Department Triage Access

**Clinical Context**: Emergency department nurse accessing patient information for triage assessment

**Participants**:
- **Agent**: Jane Smith, RN (Emergency Department)
- **System**: Emergency Department Information System
- **Patient**: Mary Wilson (Emergency patient, no MRN yet)

**Special Considerations**:
- Patient may not have existing MRN
- Emergency access privileges
- Time-sensitive documentation

```csharp
[Test]
public void EmergencyTriageAccess_UnknownPatient_ShouldAudit()
{
    // Arrange
    var auditEvent = AuditEvent.NewAuditEvent();
    
    // Emergency access audit
    auditEvent.TypeCode = "110112"; // Patient record access
    auditEvent.ActionCode = "C"; // Create (new patient registration)
    auditEvent.SeverityCode = "Informational";
    auditEvent.OutcomeCodeCode = "0"; // Success
    
    // Emergency nurse agent
    var nurse = auditEvent.AuditEventAgentList.AddNew();
    nurse.WhoReference = "Practitioner/NURSE456";
    nurse.WhoResourcetype = "Practitioner";
    nurse.WhoDisplay = "Jane Smith, RN (Emergency Department)";
    nurse.RoleCode = "106292003"; // Professional nurse (SNOMED CT)
    nurse.TypeCode = "110150"; // Application User
    
    // Emergency patient entity (no MRN yet)
    var patient = auditEvent.AuditEventEntityList.AddNew();
    patient.WhatReference = "Patient/TEMP-001";
    patient.WhatResourcetype = "Patient";
    patient.WhatDisplay = "Mary Wilson (DOB: 1990-05-15, Temporary ID)";
    patient.WhatIdentifiersystem = "http://hospital.org/temp-ids";
    patient.WhatIdentifiervalue = "TEMP-001";
    
    // Assert emergency access scenario
    auditEvent.ActionCode.Should().Be("C");
    nurse.RoleCode.Should().Be("106292003");
    patient.WhatIdentifiervalue.Should().StartWith("TEMP-");
}
```

---

## Clinical Documentation Scenarios

### Scenario CD-001: Physician Progress Note Documentation

**Clinical Context**: Physician documenting patient progress during hospital stay

```csharp
[Test]
public void PhysicianProgressNote_InpatientCare_ShouldAudit()
{
    // Arrange
    var auditEvent = AuditEvent.NewAuditEvent();
    
    // Progress note documentation
    auditEvent.TypeCode = "110110"; // Patient record
    auditEvent.ActionCode = "C"; // Create new documentation
    auditEvent.SeverityCode = "Informational";
    
    // Attending physician
    var physician = auditEvent.AuditEventAgentList.AddNew();
    physician.WhoReference = "Practitioner/DOC789";
    physician.WhoDisplay = "Dr. Michael Chen, MD (Internal Medicine)";
    physician.RoleCode = "309343006"; // Physician
    
    // Progress note entity
    var progressNote = auditEvent.AuditEventEntityList.AddNew();
    progressNote.WhatReference = "DocumentReference/PROGRESS-001";
    progressNote.WhatResourcetype = "DocumentReference";
    progressNote.WhatDisplay = "Progress Note - Day 3 Post-Op";
    progressNote.TypeCode = "18842-5"; // Discharge summary (LOINC)
    
    // Patient entity
    var patient = auditEvent.AuditEventEntityList.AddNew();
    patient.WhatReference = "Patient/12345";
    patient.WhatDisplay = "John Doe";
    
    // Assert clinical documentation
    auditEvent.ActionCode.Should().Be("C");
    progressNote.TypeCode.Should().Be("18842-5");
    auditEvent.AuditEventEntityList.Count.Should().Be(2);
}
```

---

## Medication Management Scenarios

### Scenario MM-001: Medication Administration by Nurse

**Clinical Context**: Registered nurse administering prescribed medication to patient

```csharp
[Test]
public void MedicationAdministration_NurseAdministering_ShouldAudit()
{
    // Arrange
    var auditEvent = AuditEvent.NewAuditEvent();
    
    // Medication administration audit
    auditEvent.TypeCode = "110110"; // Patient record
    auditEvent.ActionCode = "C"; // Create administration record
    auditEvent.SeverityCode = "Informational";
    auditEvent.OutcomeCodeCode = "0"; // Successful administration
    
    // Administering nurse
    var nurse = auditEvent.AuditEventAgentList.AddNew();
    nurse.WhoReference = "Practitioner/NURSE789";
    nurse.WhoDisplay = "Lisa Johnson, RN";
    nurse.RoleCode = "106292003"; // Professional nurse
    nurse.TypeCode = "110150"; // Application User
    
    // Medication administration record
    var medAdmin = auditEvent.AuditEventEntityList.AddNew();
    medAdmin.WhatReference = "MedicationAdministration/MED-ADM-001";
    medAdmin.WhatResourcetype = "MedicationAdministration";
    medAdmin.WhatDisplay = "Lisinopril 10mg PO - Administered";
    medAdmin.TypeCode = "182836005"; // Review of medication (SNOMED CT)
    
    // Patient entity
    var patient = auditEvent.AuditEventEntityList.AddNew();
    patient.WhatReference = "Patient/12345";
    patient.WhatDisplay = "John Doe";
    
    // Assert medication administration
    auditEvent.ActionCode.Should().Be("C");
    nurse.RoleCode.Should().Be("106292003");
    medAdmin.WhatResourcetype.Should().Be("MedicationAdministration");
}
```

### Scenario MM-002: Pharmacist Medication Reconciliation

**Clinical Context**: Clinical pharmacist reviewing and reconciling patient medications

```csharp
[Test]
public void MedicationReconciliation_PharmacistReview_ShouldAudit()
{
    // Arrange
    var auditEvent = AuditEvent.NewAuditEvent();
    
    // Medication reconciliation audit
    auditEvent.TypeCode = "110112"; // Patient record access
    auditEvent.ActionCode = "U"; // Update medication list
    auditEvent.SeverityCode = "Informational";
    
    // Clinical pharmacist
    var pharmacist = auditEvent.AuditEventAgentList.AddNew();
    pharmacist.WhoReference = "Practitioner/PHARM001";
    pharmacist.WhoDisplay = "Dr. Robert Kim, PharmD";
    pharmacist.RoleCode = "106291006"; // Pharmacist (SNOMED CT)
    
    // Medication reconciliation entity
    var medRecon = auditEvent.AuditEventEntityList.AddNew();
    medRecon.WhatReference = "List/MED-RECON-001";
    medRecon.WhatResourcetype = "List";
    medRecon.WhatDisplay = "Admission Medication Reconciliation";
    medRecon.TypeCode = "182836005"; // Review of medication
    
    // Assert pharmacist reconciliation
    pharmacist.RoleCode.Should().Be("106291006");
    auditEvent.ActionCode.Should().Be("U");
}
```

---

## Diagnostic Imaging Scenarios

### Scenario DI-001: Radiologist Accessing DICOM Images

**Clinical Context**: Radiologist reviewing CT scan images for diagnostic interpretation

```csharp
[Test]
public void DicomImageAccess_RadiologistReview_ShouldAudit()
{
    // Arrange
    var auditEvent = AuditEvent.NewAuditEvent();
    
    // DICOM image access audit
    auditEvent.TypeCode = "110112"; // Patient record access
    auditEvent.ActionCode = "R"; // Read/View
    auditEvent.SeverityCode = "Informational";
    auditEvent.OutcomeCodeCode = "0"; // Success
    
    // Radiologist agent
    var radiologist = auditEvent.AuditEventAgentList.AddNew();
    radiologist.WhoReference = "Practitioner/RAD001";
    radiologist.WhoDisplay = "Dr. Jennifer Martinez, MD (Radiology)";
    radiologist.RoleCode = "66862007"; // Radiologist (SNOMED CT)
    radiologist.TypeCode = "110150"; // Application User
    
    // PACS workstation
    var pacsWorkstation = auditEvent.AuditEventAgentList.AddNew();
    pacsWorkstation.WhoReference = "Device/PACS-WS-001";
    pacsWorkstation.WhoDisplay = "PACS Workstation #1";
    pacsWorkstation.TypeCode = "110153"; // Source Media
    pacsWorkstation.NetworkAccessPointReference = "192.168.2.100";
    
    // DICOM Study entity
    var dicomStudy = auditEvent.AuditEventEntityList.AddNew();
    dicomStudy.WhatReference = "ImagingStudy/STUDY-001";
    dicomStudy.WhatResourcetype = "ImagingStudy";
    dicomStudy.WhatDisplay = "CT Chest w/o Contrast - Study Date: 2025-01-15";
    dicomStudy.WhatIdentifiersystem = "urn:dicom:uid";
    dicomStudy.WhatIdentifiervalue = "1.2.840.113619.2.5.1762583153.215519.978957063.78";
    dicomStudy.TypeCode = "113014"; // Study (DICOM)
    
    // Patient entity
    var patient = auditEvent.AuditEventEntityList.AddNew();
    patient.WhatReference = "Patient/12345";
    patient.WhatDisplay = "John Doe";
    patient.TypeCode = "1"; // Person (RFC 3881)
    
    // Assert DICOM access
    radiologist.RoleCode.Should().Be("66862007");
    dicomStudy.WhatIdentifiersystem.Should().Be("urn:dicom:uid");
    dicomStudy.TypeCode.Should().Be("113014");
}
```

---

## Security and Compliance Scenarios

### Scenario SC-001: Failed Authentication Attempt

**Clinical Context**: Multiple failed login attempts triggering security audit

```csharp
[Test]
public void FailedAuthentication_MultipleAttempts_ShouldAudit()
{
    // Arrange
    var auditEvent = AuditEvent.NewAuditEvent();
    
    // Failed authentication audit
    auditEvent.TypeCode = "110114"; // User Authentication
    auditEvent.ActionCode = "E"; // Execute (authentication attempt)
    auditEvent.SeverityCode = "Major"; // Security event
    auditEvent.OutcomeCodeCode = "4"; // Major failure
    auditEvent.OutcomeCodeDisplay = "Authentication Failed";
    
    // Unknown/failed user agent
    var unknownUser = auditEvent.AuditEventAgentList.AddNew();
    unknownUser.WhoDisplay = "Unknown User (Login: jdoe123)";
    unknownUser.TypeCode = "110150"; // Application User
    unknownUser.NetworkAccessPointReference = "192.168.1.200";
    unknownUser.NetworkAccessPointType = "1"; // Machine Name
    
    // Authentication system
    var authSystem = auditEvent.AuditEventAgentList.AddNew();
    authSystem.WhoReference = "Device/AUTH-001";
    authSystem.WhoDisplay = "Hospital Authentication System";
    authSystem.TypeCode = "110153"; // Source Media
    
    // Assert security audit
    auditEvent.TypeCode.Should().Be("110114");
    auditEvent.OutcomeCodeCode.Should().Be("4");
    auditEvent.SeverityCode.Should().Be("Major");
    unknownUser.NetworkAccessPointReference.Should().NotBeNullOrEmpty();
}
```

### Scenario SC-002: Unauthorized Data Access Attempt

**Clinical Context**: User attempting to access patient data outside their authorization

```csharp
[Test]
public void UnauthorizedDataAccess_OutsideAuthorization_ShouldAudit()
{
    // Arrange
    var auditEvent = AuditEvent.NewAuditEvent();
    
    // Unauthorized access audit
    auditEvent.TypeCode = "110112"; // Patient record access
    auditEvent.ActionCode = "R"; // Read attempt
    auditEvent.SeverityCode = "Critical"; // Security violation
    auditEvent.OutcomeCodeCode = "8"; // Serious failure
    auditEvent.OutcomeCodeDisplay = "Access Denied - Insufficient Privileges";
    
    // User attempting unauthorized access
    var unauthorizedUser = auditEvent.AuditEventAgentList.AddNew();
    unauthorizedUser.WhoReference = "Practitioner/DOC999";
    unauthorizedUser.WhoDisplay = "Dr. John Smith, MD (Orthopedics)";
    unauthorizedUser.RoleCode = "309343006"; // Physician
    unauthorizedUser.TypeCode = "110150"; // Application User
    
    // Patient data attempted to access
    var restrictedPatient = auditEvent.AuditEventEntityList.AddNew();
    restrictedPatient.WhatReference = "Patient/VIP-001";
    restrictedPatient.WhatResourcetype = "Patient";
    restrictedPatient.WhatDisplay = "Confidential Patient (Restricted Access)";
    restrictedPatient.TypeCode = "1"; // Person
    restrictedPatient.SecuritylabelCode = "R"; // Restricted
    
    // Assert unauthorized access
    auditEvent.OutcomeCodeCode.Should().Be("8");
    auditEvent.SeverityCode.Should().Be("Critical");
    restrictedPatient.SecuritylabelCode.Should().Be("R");
}
```

---

## Emergency Care Scenarios

### Scenario EC-001: Break Glass Emergency Access

**Clinical Context**: Emergency physician accessing restricted patient data using break glass protocol

```csharp
[Test]
public void BreakGlassAccess_EmergencyScenario_ShouldAudit()
{
    // Arrange
    var auditEvent = AuditEvent.NewAuditEvent();
    
    // Break glass emergency access
    auditEvent.TypeCode = "110112"; // Patient record access
    auditEvent.ActionCode = "R"; // Read access
    auditEvent.SeverityCode = "Warning"; // Special access mode
    auditEvent.OutcomeCodeCode = "0"; // Success
    auditEvent.OutcomeCodeDisplay = "Emergency Access Granted";
    
    // Emergency physician
    var emergencyDoc = auditEvent.AuditEventAgentList.AddNew();
    emergencyDoc.WhoReference = "Practitioner/EMERG001";
    emergencyDoc.WhoDisplay = "Dr. Amanda Rodriguez, MD (Emergency Medicine)";
    emergencyDoc.RoleCode = "309343006"; // Physician
    emergencyDoc.TypeCode = "110150"; // Application User
    
    // Break glass authorization
    var breakGlassAuth = auditEvent.AuditEventEntityList.AddNew();
    breakGlassAuth.WhatReference = "Consent/BREAKGLASS-001";
    breakGlassAuth.WhatResourcetype = "Consent";
    breakGlassAuth.WhatDisplay = "Emergency Break Glass Authorization";
    breakGlassAuth.TypeCode = "EMRGONLY"; // Emergency only access
    
    // Emergency patient
    var patient = auditEvent.AuditEventEntityList.AddNew();
    patient.WhatReference = "Patient/12345";
    patient.WhatDisplay = "John Doe (Emergency Patient)";
    patient.SecuritylabelCode = "R"; // Restricted, but accessed via break glass
    
    // Assert break glass access
    auditEvent.SeverityCode.Should().Be("Warning");
    breakGlassAuth.TypeCode.Should().Be("EMRGONLY");
    patient.SecuritylabelCode.Should().Be("R");
}
```

---

## Administrative Scenarios

### Scenario AD-001: Patient Data Export for Research

**Clinical Context**: Research coordinator exporting de-identified patient data for approved study

```csharp
[Test]
public void PatientDataExport_ResearchPurpose_ShouldAudit()
{
    // Arrange
    var auditEvent = AuditEvent.NewAuditEvent();
    
    // Research data export audit
    auditEvent.TypeCode = "110106"; // Export
    auditEvent.ActionCode = "R"; // Read/Extract
    auditEvent.SeverityCode = "Informational";
    auditEvent.OutcomeCodeCode = "0"; // Success
    
    // Research coordinator
    var researcher = auditEvent.AuditEventAgentList.AddNew();
    researcher.WhoReference = "Practitioner/RESEARCH001";
    researcher.WhoDisplay = "Dr. Patricia Wilson, PhD (Clinical Research)";
    researcher.RoleCode = "224608005"; // Administrative healthcare staff
    researcher.TypeCode = "110150"; // Application User
    
    // Research data export
    var dataExport = auditEvent.AuditEventEntityList.AddNew();
    dataExport.WhatReference = "DocumentReference/EXPORT-001";
    dataExport.WhatResourcetype = "DocumentReference";
    dataExport.WhatDisplay = "De-identified Patient Dataset - Study IRB-2025-001";
    dataExport.TypeCode = "RESEARCH"; // Research data
    dataExport.SecuritylabelCode = "N"; // Normal (de-identified)
    
    // IRB approval reference
    var irbApproval = auditEvent.AuditEventEntityList.AddNew();
    irbApproval.WhatReference = "DocumentReference/IRB-2025-001";
    irbApproval.WhatResourcetype = "DocumentReference";
    irbApproval.WhatDisplay = "IRB Approval - Cardiac Outcomes Study";
    
    // Assert research export
    auditEvent.TypeCode.Should().Be("110106");
    dataExport.SecuritylabelCode.Should().Be("N");
    auditEvent.AuditEventEntityList.Count.Should().Be(2);
}
```

---

## Integration and Interoperability Scenarios

### Scenario II-001: HIE Data Exchange

**Clinical Context**: Health Information Exchange (HIE) sharing patient data between hospitals

```csharp
[Test]
public void HIEDataExchange_InterhospitalTransfer_ShouldAudit()
{
    // Arrange
    var auditEvent = AuditEvent.NewAuditEvent();
    
    // HIE data exchange audit
    auditEvent.TypeCode = "110107"; // Import/Export
    auditEvent.ActionCode = "R"; // Read for transfer
    auditEvent.SeverityCode = "Informational";
    auditEvent.OutcomeCodeCode = "0"; // Success
    
    // Sending hospital system
    var sendingHospital = auditEvent.AuditEventAgentList.AddNew();
    sendingHospital.WhoReference = "Organization/HOSP-001";
    sendingHospital.WhoResourcetype = "Organization";
    sendingHospital.WhoDisplay = "General Hospital - EMR System";
    sendingHospital.TypeCode = "110153"; // Source Media
    sendingHospital.NetworkAccessPointReference = "hie.generalhospital.org";
    
    // Receiving hospital system
    var receivingHospital = auditEvent.AuditEventAgentList.AddNew();
    receivingHospital.WhoReference = "Organization/HOSP-002";
    receivingHospital.WhoResourcetype = "Organization";
    receivingHospital.WhoDisplay = "Regional Medical Center - EMR System";
    receivingHospital.TypeCode = "110152"; // Destination Media
    receivingHospital.NetworkAccessPointReference = "hie.regionalmed.org";
    
    // Patient transfer summary
    var transferSummary = auditEvent.AuditEventEntityList.AddNew();
    transferSummary.WhatReference = "Bundle/TRANSFER-001";
    transferSummary.WhatResourcetype = "Bundle";
    transferSummary.WhatDisplay = "Patient Transfer Summary - John Doe";
    transferSummary.TypeCode = "18761-7"; // Provider-unspecified transfer summary
    
    // Patient entity
    var patient = auditEvent.AuditEventEntityList.AddNew();
    patient.WhatReference = "Patient/12345";
    patient.WhatDisplay = "John Doe";
    
    // Assert HIE exchange
    auditEvent.TypeCode.Should().Be("110107");
    sendingHospital.TypeCode.Should().Be("110153");
    receivingHospital.TypeCode.Should().Be("110152");
    transferSummary.TypeCode.Should().Be("18761-7");
}
```

---

## Test Data Management

### Standard Test Patients

```csharp
public static class TestPatients
{
    public static readonly TestPatient JohnDoe = new TestPatient
    {
        Reference = "Patient/12345",
        Display = "John Doe (DOB: 1985-01-01, MRN: 12345)",
        MRN = "12345",
        DateOfBirth = new DateTime(1985, 1, 1)
    };
    
    public static readonly TestPatient VIPPatient = new TestPatient
    {
        Reference = "Patient/VIP-001",
        Display = "Confidential Patient (Restricted Access)",
        SecurityLabel = "R", // Restricted
        MRN = "VIP-001"
    };
    
    public static readonly TestPatient EmergencyPatient = new TestPatient
    {
        Reference = "Patient/TEMP-001",
        Display = "Mary Wilson (DOB: 1990-05-15, Temporary ID)",
        MRN = "TEMP-001",
        DateOfBirth = new DateTime(1990, 5, 15)
    };
}
```

### Standard Healthcare Providers

```csharp
public static class TestProviders
{
    public static readonly TestProvider PrimaryCarePhysician = new TestProvider
    {
        Reference = "Practitioner/DOC123",
        Display = "Dr. Sarah Johnson, MD",
        Role = "309343006", // Physician (SNOMED CT)
        Specialty = "Primary Care"
    };
    
    public static readonly TestProvider EmergencyNurse = new TestProvider
    {
        Reference = "Practitioner/NURSE456",
        Display = "Jane Smith, RN (Emergency Department)",
        Role = "106292003", // Professional nurse (SNOMED CT)
        Department = "Emergency Department"
    };
    
    public static readonly TestProvider ClinicalPharmacist = new TestProvider
    {
        Reference = "Practitioner/PHARM001",
        Display = "Dr. Robert Kim, PharmD",
        Role = "106291006", // Pharmacist (SNOMED CT)
        Specialty = "Clinical Pharmacy"
    };
}
```

### Healthcare Workflow Templates

```csharp
public static class WorkflowTemplates
{
    public static AuditEvent CreatePatientAccessAudit(TestProvider provider, TestPatient patient)
    {
        var audit = AuditEvent.NewAuditEvent();
        audit.TypeCode = "110112"; // Patient record access
        audit.ActionCode = "R"; // Read
        audit.SeverityCode = "Informational";
        audit.RecordedDatevalue = DateTime.UtcNow;
        
        var agent = audit.AuditEventAgentList.AddNew();
        agent.WhoReference = provider.Reference;
        agent.WhoDisplay = provider.Display;
        agent.RoleCode = provider.Role;
        
        var entity = audit.AuditEventEntityList.AddNew();
        entity.WhatReference = patient.Reference;
        entity.WhatDisplay = patient.Display;
        entity.SecuritylabelCode = patient.SecurityLabel;
        
        return audit;
    }
    
    public static AuditEvent CreateMedicationAdministrationAudit(TestProvider nurse, TestPatient patient, string medication)
    {
        var audit = AuditEvent.NewAuditEvent();
        audit.TypeCode = "110110"; // Patient record
        audit.ActionCode = "C"; // Create administration record
        audit.SeverityCode = "Informational";
        
        var nurseAgent = audit.AuditEventAgentList.AddNew();
        nurseAgent.WhoReference = nurse.Reference;
        nurseAgent.WhoDisplay = nurse.Display;
        nurseAgent.RoleCode = nurse.Role;
        
        var medEntity = audit.AuditEventEntityList.AddNew();
        medEntity.WhatReference = $"MedicationAdministration/{Guid.NewGuid()}";
        medEntity.WhatResourcetype = "MedicationAdministration";
        medEntity.WhatDisplay = $"{medication} - Administered";
        
        return audit;
    }
}
```

## Compliance Validation

### FHIR R4 Validation Tests

```csharp
[Test]
public void AuditEvent_ShouldComplyWithFHIRR4()
{
    // Arrange
    var auditEvent = WorkflowTemplates.CreatePatientAccessAudit(
        TestProviders.PrimaryCarePhysician, 
        TestPatients.JohnDoe);
    
    // Act & Assert - FHIR R4 compliance
    auditEvent.Should().NotBeNull();
    
    // Required elements (FHIR R4 cardinality 1..1)
    auditEvent.TypeCode.Should().NotBeNullOrEmpty(); // type 1..1
    auditEvent.RecordedDatevalue.Should().NotBeNull(); // recorded 1..1
    auditEvent.AuditEventAgentList.Count.Should().BeGreaterThan(0); // agent 1..*
    
    // Verify agent structure
    var agent = auditEvent.AuditEventAgentList[0];
    agent.WhoReference.Should().NotBeNullOrEmpty(); // agent.who required when present
    agent.RoleCode.Should().NotBeNullOrEmpty(); // agent.role recommended
    
    // Verify entity structure  
    if (auditEvent.AuditEventEntityList.Count > 0)
    {
        var entity = auditEvent.AuditEventEntityList[0];
        entity.WhatReference.Should().NotBeNullOrEmpty(); // entity.what
    }
}
```

---

## Performance and Load Testing Scenarios

### High-Volume Audit Scenarios

```csharp
[Test]
public void HighVolumeAuditCreation_ShouldMaintainPerformance()
{
    // Arrange
    var stopwatch = System.Diagnostics.Stopwatch.StartNew();
    var auditEvents = new List<AuditEvent>();
    
    // Act - Create 1000 audit events
    for (int i = 0; i < 1000; i++)
    {
        var audit = WorkflowTemplates.CreatePatientAccessAudit(
            TestProviders.PrimaryCarePhysician,
            TestPatients.JohnDoe);
        auditEvents.Add(audit);
    }
    
    stopwatch.Stop();
    
    // Assert performance requirements
    stopwatch.ElapsedMilliseconds.Should().BeLessThan(10000); // < 10 seconds
    auditEvents.Count.Should().Be(1000);
    
    // Verify average creation time
    var avgTimePerAudit = stopwatch.ElapsedMilliseconds / 1000.0;
    avgTimePerAudit.Should().BeLessThan(10); // < 10ms per audit
}
```

---

This comprehensive healthcare test scenarios documentation provides real-world clinical contexts for testing the AuditEventObjects library, ensuring compliance with healthcare standards and covering the full spectrum of healthcare audit requirements.

---

**Document Control**
- **Created**: January 2025
- **Healthcare Standards**: FHIR R4, DICOM RFC 3881, HIPAA Security Rule
- **Clinical Review**: Required for healthcare accuracy
- **Update Frequency**: Quarterly or when standards change
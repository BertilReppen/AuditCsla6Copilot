using System;
using System.Threading.Tasks;
using NUnit.Framework;
using FluentAssertions;
using Audit.Version5;
using Audit.Version5.Services;

namespace AuditEventObjects.Tests.Integration
{
    /// <summary>
    /// Integration tests that test complete workflows across multiple AuditEvent objects
    /// </summary>
    [TestFixture]
    public class AuditEventIntegrationTests : BaseAuditEventTest
    {
        [Test]
        public async Task CompleteHealthcareAuditWorkflow_ShouldWork()
        {
            // This test demonstrates a complete healthcare audit scenario
            // Note: This test creates objects but doesn't save them to avoid database dependencies
            
            // Arrange & Act - Create a complete audit event with agents and entities
            var auditEvent = await AuditEvent.NewAuditEventAsync();
            
            // Set up the main audit event for patient record access
            auditEvent.TypeCode = "110112"; // Patient record access
            auditEvent.ActionCode = "R"; // Read
            auditEvent.SeverityCode = "Informational";
            auditEvent.RecordedDatevalue = DateTime.UtcNow;
            auditEvent.OccurredDateDatevalue = DateTime.UtcNow;
            auditEvent.OutcomeCodeCode = "0"; // Success
            auditEvent.OutcomeCodeDisplay = "Success";
            
            // Add agents (who performed the action)
            var agentList = auditEvent.AuditEventAgentList;
            agentList.Should().NotBeNull();
            
            var physician = agentList.AddNew();
            physician.WhoReference = "Practitioner/DOC123";
            physician.WhoResourcetype = "Practitioner";
            physician.WhoDisplay = "Dr. Sarah Johnson, MD";
            physician.TypeCode = "110150"; // Application
            physician.RoleCode = "110153"; // Source Role ID
            
            var system = agentList.AddNew();
            system.WhoReference = "Device/EMR-001";
            system.WhoResourcetype = "Device";
            system.WhoDisplay = "Hospital EMR System v2.1";
            system.TypeCode = "110150"; // Application
            system.RoleCode = "110150"; // Application
            
            // Add entities (what was accessed)
            var entityList = auditEvent.AuditEventEntityList;
            entityList.Should().NotBeNull();
            
            var patient = entityList.AddNew();
            patient.WhatReference = "Patient/12345";
            patient.WhatResourcetype = "Patient";
            patient.WhatDisplay = "John Doe (DOB: 1985-01-01, MRN: 12345)";
            //patient.TypeCode = "1"; // Person
            //patient.RoleCode = "110180"; // Study Instance UID
            //patient.LifecycleCode = "6"; // Access / Use
            //patient.SecuritylabelCode = "R"; // Restricted
            
            var observation = entityList.AddNew();
            observation.WhatReference = "Observation/BP-20241201-001";
            observation.WhatResourcetype = "Observation";
            observation.WhatDisplay = "Blood Pressure: 120/80 mmHg on 2024-12-01";
            //observation.TypeCode = "2"; // System Object
            //observation.RoleCode = "110181"; // Study Instance UID
            //observation.LifecycleCode = "6"; // Access / Use
            
            // Assert - Verify complete audit event structure
            auditEvent.Should().NotBeNull();
            auditEvent.TypeCode.Should().Be("110112");
            auditEvent.ActionCode.Should().Be("R");
            auditEvent.IsDirty.Should().BeTrue();
            
            // Verify agents
            agentList.Count.Should().Be(2);
            agentList.Should().Contain(a => a.WhoDisplay.Contains("Dr. Sarah Johnson"));
            agentList.Should().Contain(a => a.WhoDisplay.Contains("EMR System"));
            
            // Verify entities
            entityList.Count.Should().Be(2);
            entityList.Should().Contain(e => e.WhatReference == "Patient/12345");
            entityList.Should().Contain(e => e.WhatReference == "Observation/BP-20241201-001");
            
            // Verify overall object state
            auditEvent.IsDirty.Should().BeTrue(); // Should be dirty due to child changes
        }

        [Test]
        public async Task MedicationAdministrationAudit_ShouldWork()
        {
            // Arrange & Act - Create audit for medication administration
            var auditEvent = await AuditEvent.NewAuditEventAsync();
            
            auditEvent.TypeCode = "110110"; // Patient record
            auditEvent.SubTypeCode = "110111"; // Patient record
            auditEvent.ActionCode = "C"; // Create
            auditEvent.SeverityCode = "Informational";
            auditEvent.RecordedDatevalue = DateTime.UtcNow;
            auditEvent.OutcomeCodeCode = "0"; // Success
            
            // Nurse who administered medication
            var nurse = auditEvent.AuditEventAgentList.AddNew();
            nurse.WhoReference = "Practitioner/NURSE456";
            nurse.WhoResourcetype = "Practitioner";
            nurse.WhoDisplay = "Jane Smith, RN";
            nurse.TypeCode = "110150";
            nurse.RoleCode = "110154"; // Destination Role ID
            
            // Medication entity
            var medication = auditEvent.AuditEventEntityList.AddNew();
            medication.WhatReference = "MedicationAdministration/MED-ADM-789";
            medication.WhatResourcetype = "MedicationAdministration";
            medication.WhatDisplay = "Administered Lisinopril 10mg to John Doe";
            //medication.TypeCode = "2"; // System Object
            //medication.LifecycleCode = "1"; // Origination / Creation
            
            // Patient entity
            var patient = auditEvent.AuditEventEntityList.AddNew();
            patient.WhatReference = "Patient/12345";
            patient.WhatResourcetype = "Patient";
            patient.WhatDisplay = "John Doe (MRN: 12345)";
            //patient.TypeCode = "1"; // Person
            //patient.LifecycleCode = "6"; // Access / Use
            
            // Assert
            auditEvent.ActionCode.Should().Be("C");
            auditEvent.AuditEventAgentList.Count.Should().Be(1);
            auditEvent.AuditEventEntityList.Count.Should().Be(2);
            auditEvent.AuditEventAgentList[0].WhoDisplay.Should().Contain("Jane Smith");
            auditEvent.AuditEventEntityList.Should().Contain(e => e.WhatResourcetype == "MedicationAdministration");
            auditEvent.AuditEventEntityList.Should().Contain(e => e.WhatResourcetype == "Patient");
        }

        [Test]
        public async Task SecurityViolationAudit_ShouldWork()
        {
            // Arrange & Act - Create audit for security violation
            var auditEvent = await AuditEvent.NewAuditEventAsync();
            
            auditEvent.TypeCode = "110114"; // User Authentication
            auditEvent.ActionCode = "E"; // Execute
            auditEvent.SeverityCode = "Major";
            auditEvent.RecordedDatevalue = DateTime.UtcNow;
            auditEvent.OutcomeCodeCode = "4"; // Major failure
            auditEvent.OutcomeCodeDisplay = "Major failure";
            auditEvent.OutcomeDetailText = "Failed login attempt - account locked";
            
            // User who attempted unauthorized access
            var unauthorizedUser = auditEvent.AuditEventAgentList.AddNew();
            unauthorizedUser.WhoReference = "User/UNKNOWN";
            unauthorizedUser.WhoResourcetype = "Person";
            unauthorizedUser.WhoDisplay = "Unknown user (IP: 192.168.1.100)";
            unauthorizedUser.TypeCode = "110150";
            
            // System that detected the violation
            var securitySystem = auditEvent.AuditEventAgentList.AddNew();
            securitySystem.WhoReference = "Device/SECURITY-MONITOR";
            securitySystem.WhoResourcetype = "Device";
            securitySystem.WhoDisplay = "Security Monitoring System";
            securitySystem.TypeCode = "110150";
            securitySystem.RoleCode = "110150"; // Application
            
            // Security entity that was targeted
            var securityEntity = auditEvent.AuditEventEntityList.AddNew();
            securityEntity.WhatReference = "System/LOGIN";
            securityEntity.WhatResourcetype = "System";
            securityEntity.WhatDisplay = "Login System";
            //securityEntity.TypeCode = "2"; // System Object
            //securityEntity.SecuritylabelCode = "R"; // Restricted
            
            // Assert
            auditEvent.SeverityCode.Should().Be("Major");
            auditEvent.OutcomeCodeCode.Should().Be("4");
            auditEvent.AuditEventAgentList.Count.Should().Be(2);
            auditEvent.AuditEventEntityList.Count.Should().Be(1);
            auditEvent.AuditEventAgentList.Should().Contain(a => a.WhoDisplay.Contains("Unknown user"));
            auditEvent.AuditEventAgentList.Should().Contain(a => a.WhoDisplay.Contains("Security Monitoring"));
        }

        [Test]
        public void ServiceLocator_ShouldBeInitialized()
        {
            // Assert - Service locator should be properly initialized from base class
            Assert.DoesNotThrow(() =>
            {
                var auditEventService = AuditEventServiceLocator.AuditEventService;
                var agentListService = AuditEventServiceLocator.AuditEventAgentListService;
                var entityListService = AuditEventServiceLocator.AuditEventEntityListService;
                
                auditEventService.Should().NotBeNull();
                agentListService.Should().NotBeNull();
                entityListService.Should().NotBeNull();
            });
        }

        [Test]
        public async Task CriteriaBasedSearch_ShouldWork()
        {
            // Arrange
            var criteria = new AuditEventCriteria();
            criteria.SeverityCode = "Informational";
            criteria.OutcomeCodeSystem = "http://terminology.hl7.org/CodeSystem/audit-event-outcome";
            criteria.MetaVersionid = "4.0.1";

            // Act & Assert - Should not throw, results depend on data
            Assert.DoesNotThrowAsync(async () =>
            {
                var agentList = await AuditEventAgentList.GetByCriteriaAsync(criteria);
                var entityList = await AuditEventEntityList.GetByCriteriaAsync(criteria);
                var exists = await AuditEvent.ExistsAsync(criteria);
                
                agentList.Should().NotBeNull();
                entityList.Should().NotBeNull();
                // exists result depends on actual data
            });
        }

        [Test]
        public void ObjectFactory_Attributes_ShouldBePresent()
        {
            // Assert - Check that CSLA object factory attributes are properly applied
            var auditEventType = typeof(AuditEvent);
            var agentType = typeof(AuditEventAgent);
            var entityType = typeof(AuditEventEntity);
            var agentListType = typeof(AuditEventAgentList);
            var entityListType = typeof(AuditEventEntityList);

            // These are partial classes, so we check they are properly configured for CSLA
            auditEventType.Should().BeDecoratedWith<SerializableAttribute>();
            agentType.Should().BeDecoratedWith<SerializableAttribute>();
            entityType.Should().BeDecoratedWith<SerializableAttribute>();
            agentListType.Should().BeDecoratedWith<SerializableAttribute>();
            entityListType.Should().BeDecoratedWith<SerializableAttribute>();
        }

        [Test]
        public async Task CompleteWorkflow_WithChildCollections_ShouldWork()
        {
            // Test that demonstrates working with child collections through the parent object
            
            // Arrange
            var auditEvent = await AuditEvent.NewAuditEventAsync();
            auditEvent.TypeCode = "110112";
            auditEvent.ActionCode = "R";

            // Act - Work with child collections through parent
            var initialAgentCount = auditEvent.AuditEventAgentList.Count;
            var initialEntityCount = auditEvent.AuditEventEntityList.Count;

            // Add agent through parent
            var agent = auditEvent.AuditEventAgentList.AddNew();
            agent.WhoReference = "Practitioner/TEST";

            // Add entity through parent
            var entity = auditEvent.AuditEventEntityList.AddNew();
            entity.WhatReference = "Patient/TEST";

            // Assert
            auditEvent.AuditEventAgentList.Count.Should().Be(initialAgentCount + 1);
            auditEvent.AuditEventEntityList.Count.Should().Be(initialEntityCount + 1);
            auditEvent.IsDirty.Should().BeTrue(); // Parent should be dirty due to child changes
            
            // Verify the collections are accessible and functional
            auditEvent.AuditEventAgentList[initialAgentCount].WhoReference.Should().Be("Practitioner/TEST");
            auditEvent.AuditEventEntityList[initialEntityCount].WhatReference.Should().Be("Patient/TEST");
        }
    }
}
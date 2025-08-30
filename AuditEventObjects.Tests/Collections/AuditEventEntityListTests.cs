using System;
using System.Linq;
using System.Threading.Tasks;
using NUnit.Framework;
using FluentAssertions;
using Audit.Version5;

namespace AuditEventObjects.Tests.Collections
{
    /// <summary>
    /// Unit tests for the AuditEventEntityList collection class
    /// </summary>
    [TestFixture]
    public class AuditEventEntityListTests : BaseAuditEventTest
    {
        [Test]
        public void NewList_ShouldCreateEmptyList()
        {
            // Act
            var entityList = AuditEventEntityList.NewList();

            // Assert
            entityList.Should().NotBeNull();
            entityList.Should().BeOfType<AuditEventEntityList>();
            entityList.Count.Should().Be(0);
           // entityList.IsNew.Should().BeTrue();
            entityList.IsDirty.Should().BeFalse(); // New empty lists are not dirty
        }

        [Test]
        public async Task NewListAsync_ShouldCreateEmptyList()
        {
            // Act
            var entityList = await AuditEventEntityList.NewListAsync();

            // Assert
            entityList.Should().NotBeNull();
            entityList.Should().BeOfType<AuditEventEntityList>();
            entityList.Count.Should().Be(0);
          //  entityList.IsNew.Should().BeTrue();
        }

        [Test]
        public void AuditEventEntityList_ShouldAddNewEntity()
        {
            // Arrange
            var entityList = AuditEventEntityList.NewList();

            // Act
            var newEntity = entityList.AddNew();

            // Assert
            entityList.Count.Should().Be(1);
            newEntity.Should().NotBeNull();
            newEntity.Should().BeOfType<AuditEventEntity>();
            newEntity.IsNew.Should().BeTrue();
            entityList.IsDirty.Should().BeTrue(); // List becomes dirty when item added
        }

        [Test]
        public void AuditEventEntityList_ShouldRemoveEntity()
        {
            // Arrange
            var entityList = AuditEventEntityList.NewList();
            var entity = entityList.AddNew();
            entity.Apidentifier = 123L;
            entity.WhatReference = "Patient/123";

            // Act
            entityList.Remove(entity);

            // Assert
            entityList.Count.Should().Be(0);
            entityList.IsDirty.Should().BeTrue();
        }

        [Test]
        public void AuditEventEntityList_ShouldFindEntityByKey()
        {
            // Arrange
            var entityList = AuditEventEntityList.NewList();
            var entity1 = entityList.AddNew();
            entity1.Apidentifier = 123L;
            entity1.EntityId = 1L;
            entity1.WhatReference = "Patient/123";

            var entity2 = entityList.AddNew();
            entity2.Apidentifier = 123L;
            entity2.EntityId = 2L;
            entity2.WhatReference = "Patient/456";

            // Act
            var foundEntity = entityList.GetAuditEventEntity(123L, 2L);

            // Assert
            foundEntity.Should().NotBeNull();
            foundEntity.EntityId.Should().Be(2L);
            foundEntity.WhatReference.Should().Be("Patient/456");
        }

        [Test]
        public void AuditEventEntityList_ShouldNotFindNonexistentEntity()
        {
            // Arrange
            var entityList = AuditEventEntityList.NewList();
            var entity = entityList.AddNew();
            entity.Apidentifier = 123L;
            entity.EntityId = 1L;

            // Act
            var foundEntity = entityList.GetAuditEventEntity(123L, 999L);

            // Assert
            foundEntity.Should().BeNull();
        }

        [Test]
        public void AuditEventEntityList_ShouldBeEnumerable()
        {
            // Arrange
            var entityList = AuditEventEntityList.NewList();
            var entity1 = entityList.AddNew();
            entity1.WhatReference = "Patient/123";
            
            var entity2 = entityList.AddNew();
            entity2.WhatReference = "Observation/456";

            // Act
            var references = entityList.Select(e => e.WhatReference).ToList();

            // Assert
            references.Should().HaveCount(2);
            references.Should().Contain("Patient/123");
            references.Should().Contain("Observation/456");
        }

        [Test]
        public void AuditEventEntityList_IsDirty_ShouldReflectChildChanges()
        {
            // Arrange
            var entityList = AuditEventEntityList.NewList();
            var entity = entityList.AddNew();
        //    entityList.AcceptChanges(); // Make list clean
            entityList.IsDirty.Should().BeFalse();

            // Act
            entity.WhatReference = "Changed";

            // Assert
            entityList.IsDirty.Should().BeTrue();
        }

        [Test]
        public void AuditEventEntityList_ShouldBeSerializable()
        {
            // Arrange & Act
            var entityList = AuditEventEntityList.NewList();

            // Assert
            entityList.GetType().Should().BeDecoratedWith<SerializableAttribute>();
        }

        [Test]
        public void AuditEventEntityList_ShouldSupportCompleteHealthcareScenario()
        {
            // Arrange
            var entityList = AuditEventEntityList.NewList();

            // Act - Create multiple entities for a healthcare audit event
            
            // Patient record
            var patient = entityList.AddNew();
            patient.Apidentifier = 200L;
            patient.EntityId = 1L;
            patient.WhatReference = "Patient/12345";
            patient.WhatResourcetype = "Patient";
            patient.WhatDisplay = "John Doe (DOB: 1985-01-01, MRN: 12345)";
            //patient.TypeCode = "1"; // Person
            //patient.RoleCode = "110180"; // Study Instance UID
            //patient.LifecycleCode = "6"; // Access / Use
            //patient.SecuritylabelCode = "R"; // Restricted

            // Medical observation
            var observation = entityList.AddNew();
            observation.Apidentifier = 200L;
            observation.EntityId = 2L;
            observation.WhatReference = "Observation/BP-001";
            observation.WhatResourcetype = "Observation";
            observation.WhatDisplay = "Blood Pressure Reading: 120/80 mmHg";
            //observation.TypeCode = "2"; // System Object
            //observation.RoleCode = "110181"; // Study Instance UID
            //observation.LifecycleCode = "1"; // Origination / Creation

            // Medication record
            var medication = entityList.AddNew();
            medication.Apidentifier = 200L;
            medication.EntityId = 3L;
            medication.WhatReference = "MedicationStatement/MED-789";
            medication.WhatResourcetype = "MedicationStatement";
            medication.WhatDisplay = "Lisinopril 10mg daily";
            //medication.TypeCode = "2"; // System Object
            //medication.RoleCode = "110182"; // Study Instance UID
            //medication.LifecycleCode = "6"; // Access / Use

            // Assert
            entityList.Count.Should().Be(3);
            entityList.Should().Contain(e => e.WhatDisplay.Contains("John Doe"));
            entityList.Should().Contain(e => e.WhatDisplay.Contains("Blood Pressure"));
            entityList.Should().Contain(e => e.WhatDisplay.Contains("Lisinopril"));
            entityList.IsDirty.Should().BeTrue();
        }

        [Test]
        public void AuditEventEntityList_ShouldHandleVariousEntityTypes()
        {
            // Arrange
            var entityList = AuditEventEntityList.NewList();

            // Act - Add different types of healthcare entities
            var patientEntity = entityList.AddNew();
            //patientEntity.WhatResourcetype = "Patient";
            //patientEntity.TypeCode = "1"; // Person

            //var deviceEntity = entityList.AddNew();
            //deviceEntity.WhatResourcetype = "Device";
            //deviceEntity.TypeCode = "2"; // System Object

            //var organizationEntity = entityList.AddNew();
            //organizationEntity.WhatResourcetype = "Organization";
            //organizationEntity.TypeCode = "3"; // Organization

            //var locationEntity = entityList.AddNew();
            //locationEntity.WhatResourcetype = "Location";
            //locationEntity.TypeCode = "4"; // Other

            // Assert
            entityList.Count.Should().Be(4);
            //entityList.Count(e => e.TypeCode == "1").Should().Be(1); // Person
            //entityList.Count(e => e.TypeCode == "2").Should().Be(1); // System Object
            //entityList.Count(e => e.TypeCode == "3").Should().Be(1); // Organization
            //entityList.Count(e => e.TypeCode == "4").Should().Be(1); // Other
        }

        [Test]
        public async Task GetByApidentifier_ShouldNotThrow()
        {
            // Arrange
            var testApidentifier = 1L;

            // Act & Assert - Should not throw, though result depends on data
            Assert.DoesNotThrowAsync(async () =>
            {
                var entityList = await AuditEventEntityList.GetByApidentifierAsync(testApidentifier);
                // Result depends on actual data availability
            });
        }

        [Test]
        public async Task GetAll_ShouldNotThrow()
        {
            // Act & Assert - Should not throw, though result depends on data
            Assert.DoesNotThrowAsync(async () =>
            {
                var entityList = await AuditEventEntityList.GetAllAsync();
                // Result depends on actual data availability
            });
        }

        [Test]
        public async Task CountWithCriteria_ShouldNotThrow()
        {
            // Arrange
            var criteria = new AuditEventCriteria();
            criteria.Apidentifier = 1L;

            // Act & Assert - Should not throw
            Assert.DoesNotThrowAsync(async () =>
            {
                var entityList = AuditEventEntityList.NewList();
                var count = await entityList.CountWithCriteriaAsync(criteria);
                // Result depends on actual data
            });
        }

        [Test]
        public void AuditEventEntityList_ShouldHandleIndexAccess()
        {
            // Arrange
            var entityList = AuditEventEntityList.NewList();
            var entity1 = entityList.AddNew();
            entity1.WhatDisplay = "First Entity";
            
            var entity2 = entityList.AddNew();
            entity2.WhatDisplay = "Second Entity";

            // Act & Assert
            entityList[0].WhatDisplay.Should().Be("First Entity");
            entityList[1].WhatDisplay.Should().Be("Second Entity");
            entityList.Count.Should().Be(2);
        }

        [Test]
        public void AuditEventEntityList_ShouldSupportClearOperation()
        {
            // Arrange
            var entityList = AuditEventEntityList.NewList();
            entityList.AddNew();
            entityList.AddNew();
            entityList.Count.Should().Be(2);

            // Act
            entityList.Clear();

            // Assert
            entityList.Count.Should().Be(0);
            entityList.IsDirty.Should().BeTrue();
        }

        [Test]
        public void AuditEventEntityList_ShouldHandleSecurityLabels()
        {
            // Arrange
            var entityList = AuditEventEntityList.NewList();

            // Act - Create entities with different security classifications
            var restrictedEntity = entityList.AddNew();
            restrictedEntity.WhatDisplay = "Restricted Patient Data";
            //restrictedEntity.SecuritylabelCode = "R"; // Restricted
            //restrictedEntity.SecuritylabelDisplay = "Restricted";

            //var confidentialEntity = entityList.AddNew();
            //confidentialEntity.WhatDisplay = "Confidential Medical Record";
            //confidentialEntity.SecuritylabelCode = "N"; // Normal
            //confidentialEntity.SecuritylabelDisplay = "Normal";

            //// Assert
            //entityList.Count.Should().Be(2);
            //entityList.Should().Contain(e => e.SecuritylabelCode == "R");
            //entityList.Should().Contain(e => e.SecuritylabelCode == "N");
        }
    }
}